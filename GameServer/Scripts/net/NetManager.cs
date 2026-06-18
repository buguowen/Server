using GameServer.Scripts.logic;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using WebFramwork;
using EventHandler = GameServer.Scripts.logic.EventHandler;

namespace GameServer.Scripts.net
{
    class NetManager
    {
        public static Socket listenfd;
        public static Dictionary<Socket, ClientState> clients = new Dictionary<Socket, ClientState>();
        public static List<Socket> readCheck = new List<Socket>();

        

        public static long pingInterval = 10;
        public static long GetTimeStamp()
        {
            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds);
        }

        public static void StartLoop(int listenPort)
        {
            // 强制全局 Newtonsoft.Json 使用 InvariantCulture 以支持跨区域浮点数（包括科学计数法）正确解析
            Newtonsoft.Json.JsonConvert.DefaultSettings = () => new Newtonsoft.Json.JsonSerializerSettings
            {
                Culture = System.Globalization.CultureInfo.InvariantCulture
            };

            listenfd = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPAddress iPAddress = IPAddress.Parse("127.0.0.1");
            IPEndPoint iPEndPoint = new IPEndPoint(iPAddress, 8888);
            listenfd.Bind(iPEndPoint);
            listenfd.Listen(0);
            Console.WriteLine("[服务器]启动成功");

            while(true)
            {
                RestCheckRead();
                Socket.Select(readCheck, null, null, 1000);

                for(int i= readCheck.Count-1; i>=0; --i)
                {
                    Socket socket = readCheck[i];
                    if(socket == listenfd)
                    {
                        ReadListenfd();
                    }
                    else
                    {
                        ReadClientfd(socket);
                    }
                }

                Timer();
            }


        }
        //public static void Send(ClientState cs, MsgBase msg)
        //{
        //    if (cs == null) return;
        //    if (!cs.socket.Connected) return;

        //    byte[] nameBytes = MsgBase.EncodeName(msg);
        //    byte[] bodyBytes = MsgBase.Encode(msg);
        //    int len = nameBytes.Length + bodyBytes.Length;
        //    byte[] sendBytes = new byte[2 + len];

        //    sendBytes[0] = (byte)(len % 256);
        //    sendBytes[1] = (byte)(len / 256);

        //    Array.Copy(nameBytes, 0, sendBytes, 2, nameBytes.Length);
        //    Array.Copy(bodyBytes, 0, sendBytes, 2 + nameBytes.Length, bodyBytes.Length);

        //    try
        //    {
        //        cs.socket.BeginSend(sendBytes, 0, sendBytes.Length, 0, null, null);
        //    }
        //    catch(SocketException ex)
        //    {
        //        Console.WriteLine("[Socket Close On BeginSend" + ex.ToString());
        //    }
        //}
        public static void Send(ClientState cs, MsgBase msg)
        {
            if (cs == null || !cs.socket.Connected) return;
            byte[] nameBytes = MsgBase.EncodeName(msg);
            byte[] bodyBytes = MsgBase.Encode(msg);
            int len = nameBytes.Length + bodyBytes.Length;
            byte[] sendBytes = new byte[2 + len];
            sendBytes[0] = (byte)(len % 256);
            sendBytes[1] = (byte)(len / 256);
            Array.Copy(nameBytes, 0, sendBytes, 2, nameBytes.Length);
            Array.Copy(bodyBytes, 0, sendBytes, 2 + nameBytes.Length, bodyBytes.Length);
            lock (cs.sendQueue)
            {
                cs.sendQueue.Enqueue(sendBytes);
                if (!cs.isSending)
                {
                    cs.isSending = true;
                    cs.sendIdx = 0; // 重置偏移量
                    cs.socket.BeginSend(sendBytes, 0, sendBytes.Length, 0, SendCallBack, cs);
                }
            }
        }
        private static void SendCallBack(IAsyncResult ar)
        {
            ClientState cs = (ClientState)ar.AsyncState;
            int count = 0;
            try
            {
                count = cs.socket.EndSend(ar); // 获取本次实际发送的字节数
            }
            catch (Exception ex)
            {
                Console.WriteLine("[SendCallBack Error] " + ex.Message);
                return;
            }
            lock (cs.sendQueue)
            {
                cs.sendIdx += count; // 累加已发送字节数
                byte[] headBytes = cs.sendQueue.Count > 0 ? cs.sendQueue.Peek() : null;

                if (headBytes != null && cs.sendIdx >= headBytes.Length)
                {
                    // 只有当当前包完全发送完毕，才出队，并重置偏移量
                    cs.sendQueue.Dequeue();
                    cs.sendIdx = 0;
                }
                if (cs.sendQueue.Count > 0)
                {
                    // 发送当前首包的剩余部分（或下一个新包）
                    byte[] nextBytes = cs.sendQueue.Peek();
                    cs.socket.BeginSend(nextBytes, cs.sendIdx, nextBytes.Length - cs.sendIdx, 0, SendCallBack, cs);
                }
                else
                {
                    cs.isSending = false;
                }
            }
        }
        private static void Timer()
        {
            MethodInfo mei = typeof(EventHandler).GetMethod("OnTimer");
            object[] ob = { };
            mei.Invoke(null, ob);
        }

        private static void ReadClientfd(Socket clientfd)
        {
            ClientState state = clients[clientfd];
            ByteArray readBuff = state.readBuff;
            
            int count = 0;
            if(readBuff.Remain <= 0)
            {
                OnReceiveData(state);
                readBuff.MoveBytes();
            }
            if(readBuff.Remain <= 0)
            {
                Console.WriteLine("[Receive fail] msg length > buff capacity, resizing...");
                readBuff.Resize(readBuff.Capacity * 2);
            }

            try
            {
                count = clientfd.Receive(readBuff.bytes, readBuff.writeIdx, readBuff.Remain, 0);
            }
            catch(SocketException ex)
            {
                Console.WriteLine("[Receive Error]"+ ex.ToString);
                Close(state);
                return;
            }

            if(count <= 0)
            {
                Console.WriteLine("[Socket Close]" + clientfd.RemoteEndPoint.ToString());
                Close(state);
                return;
            }

            readBuff.writeIdx += count;
            OnReceiveData(state);
            readBuff.CheckAndMoveBytes();
        }

        private static void OnReceiveData(ClientState state)
        {
            if (state == null || state.socket == null || !state.socket.Connected)
            {
                return;
            }
            ByteArray readBuff = state.readBuff;
            if(readBuff.Length <= 2)
            {
                return;
            }

            Int16 bodyLength = (Int16)((readBuff.bytes[readBuff.readIdx + 1] << 8) | readBuff.bytes[readBuff.readIdx]);
            if (bodyLength <= 0 || bodyLength > 8192)
            {
                Console.WriteLine("[OnReceiveData Protocol Error] bodyLength = " + bodyLength + ". Closing connection.");
                Close(state);
                return;
            }
            if(readBuff.Length < bodyLength + 2)
            {
                return;
            }
            readBuff.readIdx += 2;

            int nameCount = 0;
            string protoName = MsgBase.DecodeName(readBuff.bytes, readBuff.readIdx, out nameCount);
            if(protoName == "")
            {
                Console.WriteLine("[OnReceiveData MsgBase.DecodeName Fail]");
                Close(state);
                return;
            }
            readBuff.readIdx += nameCount;

            int bodyCount = bodyLength - nameCount;
            MsgBase msgBase = MsgBase.Decode(protoName, readBuff.bytes, readBuff.readIdx, bodyCount);
            if (msgBase == null)
            {
                Console.WriteLine("[OnReceiveData MsgBase.Decode Fail] protoName = " + protoName);
                Close(state);
                return;
            }
            readBuff.readIdx += bodyCount;
            readBuff.CheckAndMoveBytes();

            MethodInfo mi = typeof(MsgHandler).GetMethod(protoName);
            object[] o = { state, msgBase };
            Console.WriteLine("[Receive]" + protoName);
            if(mi != null)
            {
                mi.Invoke(null, o);
            }
            else
            {
                Console.WriteLine("[OnReceiveData Invoke Fail]" + protoName);
            }

            if(readBuff.Length > 2)
            {
                OnReceiveData(state);
            }
        }

        public static void Close(ClientState state)
        {
            MethodInfo mei = typeof(EventHandler).GetMethod("OnDisconnect");
            object[] ob = { state };
            mei.Invoke(null, ob);

            state.socket.Close();
            clients.Remove(state.socket);
        }

        private static void ReadListenfd()
        {
            try
            {
                Socket clientfd = listenfd.Accept();
                Console.WriteLine("[Accept]" + clientfd.RemoteEndPoint.ToString());

                ClientState state = new ClientState();
                state.socket = clientfd;
                state.lastPingTime = GetTimeStamp();
                clients.Add(clientfd, state);
            }
            catch(SocketException ex)
            {
                Console.WriteLine("[Accept fail]"+ ex.ToString());
            }
        }

        private static void RestCheckRead()
        {
            readCheck.Clear();
            readCheck.Add(listenfd);
            foreach(ClientState client in clients.Values)
            {
                readCheck.Add(client.socket);
            }
        }
    }
}
