using GameServer.db;
using GameServer.Scripts.net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Scripts.logic
{
    public partial class EventHandler
    {
        public static void OnDisconnect(ClientState c)
        {
            Console.WriteLine("[Close]" + c.socket.RemoteEndPoint.ToString());
            
            Player player = c.player;
            if (player == null) return;

            if(player.roomId >= 0)
            {
                Room room = RoomManager.GetRoom(player.roomId);
                room.RemovePlayer(player.id);
            }

            DbManager.UpdatePlayerData(c.player.id, c.player.data);
            PlayerManager.RemovePlayer(c.player.id);

        }

        public static void OnTimer()
        {
            //CheckPing();
            RoomManager.Update();
        }

        private static void CheckPing()
        {
            long timeNow = NetManager.GetTimeStamp();
            foreach(ClientState s in NetManager.clients.Values)
            {
                if(timeNow - s.lastPingTime > NetManager.pingInterval*4)
                {
                    Console.WriteLine("[Ping Close]" + s.socket.RemoteEndPoint.ToString());
                    NetManager.Close(s);
                    return;
                }
            }
        }
    }
}
