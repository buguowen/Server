using System.Net;
using System.Net.Sockets;

namespace PollServer
{
    class ClientState
    {
        public Socket socket;
        public byte[] readBuff = new byte[1024];
    }
    internal class Program
    {
        private static Socket _listenfd;
        private static Dictionary<Socket, ClientState> clients = new Dictionary<Socket, ClientState>();
        static void Main(string[] args)
        {
            _listenfd = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            IPAddress iPAddress = IPAddress.Parse("127.0.0.1");
            IPEndPoint iPEndPoint = new IPEndPoint(iPAddress, 8888);
            _listenfd.Bind(iPEndPoint);

            _listenfd.Listen();

            while(true)
            {
                if(_listenfd.Poll(0,SelectMode.SelectRead))
                {
                    ReadListenfd(_listenfd);
                }
                foreach(ClientState s in clients.Values)
                {
                    Socket clientfd = s.socket;
                    if(clientfd.Poll(0,SelectMode.SelectRead))
                    {
                        if(!ReadClientfd(clientfd)) // 接受失败,断开连接,会改变clients字典,导致foreach循环异常,break;
                        {
                            break;
                        }
                    }
                }

                System.Threading.Thread.Sleep(1);
            }
        }

        private static bool ReadClientfd(Socket clientfd)
        {
            //Read
            ClientState state = clients[clientfd];
            int count = 0;
            try
            {
                count = clientfd.Receive(state.readBuff, 0, state.readBuff.Length, 0);
            }
            catch(SocketException ex)
            {
                clientfd.Close();
                clients.Remove(clientfd);
                Console.WriteLine("Socket Receive Failure: " + ex.ToString());
                return false;
            }
            if(count == 0)
            {
                clientfd.Close();
                clients.Remove(clientfd);
                Console.WriteLine("Socket Close");
                return false;
            }
            //Send
            string sendStr = clientfd.RemoteEndPoint.ToString() +": " + System.Text.Encoding.Default.GetString(state.readBuff, 0, count);
            byte[] sendBytes = System.Text.Encoding.Default.GetBytes(sendStr);
            foreach(ClientState s in clients.Values)
            {
                Socket socket = s.socket;
                socket.Send(sendBytes);
            }
            return true;
        }

        private static void ReadListenfd(Socket lisenfd)
        {
            Console.WriteLine("[Server] Accept.");

            Socket clientfd = lisenfd.Accept();

            ClientState clientState = new ClientState();
            clientState.socket = clientfd;

            clients.Add(clientfd, clientState);
        }
    }
}
