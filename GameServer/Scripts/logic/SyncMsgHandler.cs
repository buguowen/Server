using GameServer.Scripts.net;
using GameServer.Scripts.proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebFramwork;
using WebProto;

namespace GameServer.Scripts.logic
{
    public partial class MsgHandler
    {
        public static void MsgSyncTank(ClientState cs, MsgBase msgBase)
        {
            Console.WriteLine("[开始处理MsgSyncTank]");
            MsgSyncTank msg = (MsgSyncTank)msgBase;
            Player player = cs.player;
            if (player == null) return;

            Room room = RoomManager.GetRoom(player.roomId);
            if (room == null) return;
            if (room.status != Room.Status.FIGHT) return;

            if(Math.Abs(player.x - msg.x) > 5
                || Math.Abs(player.y - msg.y) > 5
                || Math.Abs(player.z - msg.z) > 5
                )
            {
                Console.WriteLine("疑似作弊: " + player.id);
            }

            player.x = msg.x;
            player.y = msg.y;
            player.z = msg.z;
            player.ex = msg.ex;
            player.ey = msg.ey;
            player.ez = msg.ez;

            msg.id = player.id;
            room.BroadCast(msg);
            Console.WriteLine("");
        }
        public static void MsgFire(ClientState cs, MsgBase msgBase)
        {
            MsgFire msg = (MsgFire)msgBase;
            Player player = cs.player;
            if (player == null) return;

            Room room = RoomManager.GetRoom(player.roomId);
            if (room == null) return;
            if (room.status != Room.Status.FIGHT) return;

            msg.id = player.id;
            room.BroadCast(msg);
        }
        public static void MsgHit(ClientState cs, MsgBase msgBase)
        {
            MsgHit msg = (MsgHit)msgBase;
            Player player = cs.player;
            Player targetPlayer = PlayerManager.GetPlayer(msg.targetId);
            if (player == null || targetPlayer==null) return;

            Room room = RoomManager.GetRoom(player.roomId);
            if (room == null) return;
            if (room.status != Room.Status.FIGHT) return;

            if (player.id != msg.id) return;

            int damage = 35;
            targetPlayer.hp -= damage;

            msg.id = targetPlayer.id;
            msg.hp = targetPlayer.hp;
            msg.damage = damage;
            room.BroadCast(msg);
        }

    }
}
