using System.Diagnostics;
using System.Net;
using System.Net.Sockets;


namespace Server
{
    class ClientState
    {
        public Socket socket;
        public byte[] readBuff = new byte[1024];
        public int buffCount = 0;
    }

    internal class Program
    {
        private static Socket listenfd;
        private static Dictionary<Socket, ClientState> clients = new Dictionary<Socket, ClientState>();

        
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            listenfd = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            IPAddress iPAddress = IPAddress.Parse("127.0.0.1");
            IPEndPoint iPEndPoint = new IPEndPoint(iPAddress, 8888);
            listenfd.Bind(iPEndPoint);

            listenfd.Listen(0);
            Console.WriteLine("[服务器]启动成功");

            listenfd.BeginAccept(AcceptCallBack, listenfd);

            Console.ReadLine();
           /* while (true)
            {
                Socket connfd = listenfd.Accept();
                Console.WriteLine("[服务器]Accept");

                byte[] recieveBytes = new byte[1024];
                int count = connfd.Receive(recieveBytes);
                string recieveStr = System.Text.Encoding.Default.GetString(recieveBytes, 0, count);
                Console.WriteLine("[服务器接收]" + recieveStr);

                string time = System.DateTime.Now.ToString();
                string sendStr = recieveStr + ", Time: " + time;
                byte[] sendBytes = System.Text.Encoding.Default.GetBytes(sendStr);
                connfd.Send(sendBytes);
            }*/
        }

        private static void AcceptCallBack(IAsyncResult ar)
        {
            try
            {
                Console.WriteLine("[Server] Accept Success.");
                Socket listenfd = (Socket)ar.AsyncState;
                Socket clientfd = listenfd.EndAccept(ar);

                ClientState state = new ClientState();
                state.socket = clientfd;
                clients.Add(clientfd, state);

                clientfd.BeginReceive(state.readBuff, state.buffCount, state.readBuff.Length - state.buffCount, 0, ReceiveCallBack, state);

                listenfd.BeginAccept(AcceptCallBack, listenfd);
            }
            catch(SocketException ex)
            {
                Console.WriteLine("Socket Accept Failure: " + ex.ToString());
            }
        }

        private static void ReceiveCallBack(IAsyncResult ar)
        {
            try
            {
                ClientState state = (ClientState)ar.AsyncState;
                Socket clientfd = state.socket;

                int count = clientfd.EndReceive(ar);
                state.buffCount += count;

                if(count == 0)
                {
                    clientfd.Close();
                    clients.Remove(clientfd);
                    Console.WriteLine("Socket Close.");
                    return;
                }

                string recvStr = System.Text.Encoding.UTF8.GetString(state.readBuff,2,count-2);
                Console.WriteLine("[Receive] recvStr: " + recvStr);

                byte[] sendBytes = new byte[count];
                Array.Copy(state.readBuff, 0, sendBytes, 0, count);

                foreach(ClientState client in clients.Values)
                {
                    client.socket.Send(sendBytes);
                }

                clientfd.BeginReceive(state.readBuff, 0, state.readBuff.Length, 0, ReceiveCallBack, state);
            }
            catch(SocketException ex)
            {
                Console.WriteLine("Socket Receive Failure: " + ex.ToString());
            }
        }

        private static void OnReceiveData(ClientState state)
        {
            // <=2: 判断是否可能有完整数据包
            //if (state.buffCount < 2) return;
            if (state.buffCount <= 2) return;

            // <2+body: 没有完整数据包
            //int bodyCount = int.Parse( System.Text.Encoding.Default.GetString(state.readBuff, 0, 2));
            Int16 bodyLength = BitConverter.ToInt16(state.readBuff, 0);
            if (state.buffCount < 2 + bodyLength) return;

            // >= 2+body: 有完整数据包
            // - 读取, 更新缓冲区, 粘包?递归处理:结束
            string bodyStr = System.Text.Encoding.Default.GetString(state.readBuff, 2, bodyLength);
            
            int start = 2 + bodyLength;
            int count = bodyLength - start;
            Array.Copy(state.readBuff, start, state.readBuff,0, count);
            //state.buffCount = count;
            state.buffCount -= start;

            if(state.buffCount > 2)
            {
                OnReceiveData(state);
            }
            
        }
    }
}
