using GameServer.Scripts.net;
using WebFramwork;
using WebProto;

namespace GameServer.Scripts.logic
{
    public partial class MsgHandler
    {
        public static void MsgStartBattle(ClientState cs, MsgBase msgBase)
        {
            MsgStartBattle msg = (MsgStartBattle)msgBase;
            Player player = cs.player;
            if (player == null)
            {
                Console.WriteLine("[MsgStartBattle Fail] player is null");
                return;
            }

            Room room = RoomManager.GetRoom(player.roomId);
            if(room == null)
            {
                Console.WriteLine($"[MsgStartBattle Fail] room is null for player {player.id} roomId {player.roomId}");
                msg.result = 1;
                player.Send(msg);
                return;
            }

            if(!room.isOwner(player.id))
            {
                Console.WriteLine($"[MsgStartBattle Fail] player {player.id} is not owner. Owner is {room.ownerId}");
                msg.result = 1;
                player.Send(msg);
                return;
            }

            if(!room.StartBattle())
            {
                Console.WriteLine($"[MsgStartBattle Fail] room.StartBattle() returned false. Room status: {room.status}");
                msg.result = 1;
                player.Send(msg);
                return;
            }

            Console.WriteLine("[MsgStartBattle Success]");
            msg.result = 0;
            player.Send(msg);
        }
        public static void MsgGetAchieve(ClientState cs, MsgBase msgBase)
        {
            MsgGetAchieve msg = (MsgGetAchieve)msgBase;
            Player player = cs.player;
            if (player == null) return;

            msg.win = player.data.win;
            msg.lose = player.data.lose;

            player.Send(msg);
        }

        public static void MsgGetRoomList(ClientState cs, MsgBase msgBase)
        {
            MsgGetRoomList msg = (MsgGetRoomList)msgBase;
            Player player = cs.player;
            if (player == null) return;

            player.Send(RoomManager.ToMsg());
        }
        public static void MsgCreateRoom(ClientState cs, MsgBase msgBase)
        {
            MsgCreateRoom msg = (MsgCreateRoom)msgBase;
            Player player = cs.player;
            if (player == null) return;

            Room room = RoomManager.AddRoom();
            room.AddPlayer(cs.player.id);

            msg.result = 0;
            player.Send(msg);
        }
        public static void MsgEnterRoom(ClientState cs, MsgBase msgBase)
        {
            MsgEnterRoom msg = (MsgEnterRoom)msgBase;
            Player player = cs.player;
            if (cs.player.roomId >= 0)
            {
                msg.result = 1;
                cs.player.Send(msg);
                return;
            }
            Room room = RoomManager.GetRoom(msg.id);
            if(room == null)
            {
                msg.result = 1;
                cs.player.Send(msg);
                return;
            }

            msg.result = room.AddPlayer(cs.player.id) ? 0 : 1;
            player.Send(msg);
        }

        public static void MsgGetRoomInfo(ClientState cs, MsgBase msgBase)
        {
            MsgGetRoomInfo msg = (MsgGetRoomInfo)msgBase;
            Player player = cs.player;
            if (player == null) return;

            Room room = RoomManager.GetRoom(cs.player.roomId);
            if (room == null)
            {
                player.Send(msg);
                return;
            }

            player.Send(room.ToMsg());
        }
        public static void MsgLeaveRoom(ClientState cs, MsgBase msgBase)
        {
            MsgLeaveRoom msg = (MsgLeaveRoom)msgBase;
            Player player = cs.player;
            if (player == null) return;

            Room room = RoomManager.GetRoom(cs.player.roomId);
            if(room == null)
            {
                msg.result = 1;
                cs.player.Send(msg);
                return;
            }

            msg.result = room.RemovePlayer(cs.player.id) ? 0 : 1;
            player.Send(msg);
        }

    }
}
