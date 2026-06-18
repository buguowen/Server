using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectServer
{
    class EventHandle
    {
        public static void OnDisconnect(ClientState state)
        {
            Console.WriteLine("Disconnect: " + state.socket.RemoteEndPoint.ToString());

            //
            string desc = state.socket.RemoteEndPoint.ToString();
            string sendStr = "Leave|" + desc + ",";
            byte[] sendBytes = System.Text.Encoding.Default.GetBytes(sendStr);

            foreach(ClientState s in Program.clients.Values)
            {
                s.socket.Send(sendBytes);
            }
        }

        public static void OnConnect(ClientState state)
        {
            Console.WriteLine("Connect: " + state.socket.RemoteEndPoint.ToString());
        }
    }
}
