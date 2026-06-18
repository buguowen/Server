using GameServer.Scripts.logic;
using System.Net.Sockets;
using WebFramwork;


namespace GameServer.Scripts.net
{
    public class ClientState
    {
        public Socket socket;
        public ByteArray readBuff = new ByteArray();

        public Queue<byte[]> sendQueue = new Queue<byte[]>();
        public bool isSending = false;
        public int sendIdx = 0; // 记录当前队列首包已发送的字节数


        public long lastPingTime = 0;

        public Player player;
    }
}
