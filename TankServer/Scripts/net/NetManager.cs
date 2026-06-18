using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TankServer.Scripts.net
{
    class NetManager
    {
        public static Socket listenfd;
        public static Dictionary<Socket, ClientState> clients;
    }
}
