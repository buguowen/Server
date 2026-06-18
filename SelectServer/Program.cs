using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reflection;

namespace SelectServer
{
    class ClientState
    {
        public Socket socket;
        public byte[] readBuff = new byte[1024];

        public int hp = -100;
        public float x = 0;
        public float y = 0;
        public float z = 0;
        public float eulY = 0;
    }
    internal class Program
    {
        private static Socket _listenfd;
        public static Dictionary<Socket, ClientState> clients = new Dictionary<Socket, ClientState>();
        static void Main(string[] args)
        {
            _listenfd = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPAddress iPAddress = IPAddress.Parse("127.0.0.1");
            IPEndPoint iPEndPoint = new IPEndPoint(iPAddress, 8888);
            _listenfd.Bind(iPEndPoint);
            _listenfd.Listen();
            Console.WriteLine("[Server] Init Success.");

            List<Socket> readSelectList = new List<Socket>();
            while(true)
            {
                readSelectList.Clear();
                readSelectList.Add(_listenfd);
                foreach(Socket socket in clients.Keys)
                {
                    readSelectList.Add(socket);
                }

                Socket.Select(readSelectList, null, null, 0);

                foreach(Socket socket in readSelectList)
                {
                    if(socket == _listenfd)
                    {
                        ReadListenfd(_listenfd);
                    }
                    else
                    {
                        ReadClientfd(socket);
                    }
                }

                System.Threading.Thread.Sleep(1);
            }
        }

        private static bool ReadClientfd(Socket socket)
        {
            ClientState state = clients[socket];
            int count = 0;
            try
            {
                count = socket.Receive(state.readBuff);
            }
            catch(SocketException ex)
            {
                MethodInfo mei = typeof(EventHandle).GetMethod("OnDisconnect");
                object[] obj = { state };
                mei.Invoke(null, obj);

                socket.Close();
                clients.Remove(socket);
                Console.WriteLine("Socket Receive Failure: " + ex.ToString());
                return false;
            }
            if(count <= 0) // <=
            {
                MethodInfo mei = typeof(EventHandle).GetMethod("OnDisconnect");
                object[] obj = { state };
                mei.Invoke(null, obj);

                socket.Close();
                clients.Remove(socket);
                Console.WriteLine("Socket Close.");
                return false;
            }
            Console.WriteLine("[Server] Receive: " + count.ToString());

            //Decoding
            string recvStr = System.Text.Encoding.Default.GetString(state.readBuff, 0, count);
            Console.WriteLine("[Server] Receive: " + recvStr);
            string[] split = recvStr.Split('|');
            string msgName = split[0];
            string msgArgs = split[1];
            string fullName = "Msg" + msgName;
            MethodInfo mi = typeof(MsgHandle).GetMethod(fullName);
            object[] o = { state, msgArgs };
            mi.Invoke(null, o);

            //Send
            string sendStr = recvStr;
            byte[] sendBytes = System.Text.Encoding.Default.GetBytes(sendStr);

            foreach(Socket s in clients.Keys)
            {
                s.Send(sendBytes);
            }
            Console.WriteLine("[Server] Send: " + sendStr);
            return true;
        }

        private static void ReadListenfd(Socket listenfd)
        {
            Socket clientfd = listenfd.Accept();
            ClientState state = new ClientState();
            state.socket = clientfd;
            clients.Add(clientfd, state);

            MethodInfo mei = typeof(EventHandle).GetMethod("OnConnect");
            object[] obj = { state };
            mei.Invoke(null, obj);

            Console.WriteLine("[Server] Accept.");
        }
    }
}
