using GameServer.db;
using GameServer.Scripts.net;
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
        public static void MsgRegister(ClientState cs, MsgBase msgBase)
        {
            MsgRegister msg = (MsgRegister)msgBase;

            //if(!DbManager.Register(msg.id, msg.pw))
            //{
            //    msg.result = 1;
            //}

            //if(!DbManager.CreatePlayer(msg.id))
            //{
            //    msg.result = 1;
            //}
            if(DbManager.Register(msg.id,msg.pw))
            {
                DbManager.CreatePlayer(msg.id);
                msg.result = 0;
            }
            else
            {
                msg.result = 1;
            }

            NetManager.Send(cs, msg);
        }
        public static void MsgLogin(ClientState cs, MsgBase msgBase)
        {
            MsgLogin msg = (MsgLogin)msgBase;
            if(!DbManager.IsAccountExist(msg.id))
            {
                msg.result = 1;
                NetManager.Send(cs, msg);
                return;
            }
            else if(!DbManager.CheckPassword(msg.id,msg.pw))
            {
                msg.result = 1;
                NetManager.Send(cs, msg);
                return;
            }
            else if(cs.player != null) //同一个程序不允许多次登录(一个端口对应一个Player)
            {
                msg.result = 1;
                NetManager.Send(cs, msg);
                return;
            }

            if (PlayerManager.isOnline(msg.id)) //不同端口登录同一Player, 踢出之前的Player
            {
                Player other = PlayerManager.GetPlayer(msg.id);
                MsgKick msgKick = new MsgKick();
                msgKick.reason = 1;
                other.Send(msgKick);
                NetManager.Close(other.state);
            }

            PlayerData playerData = DbManager.GetPlayerData(msg.id);
            if(playerData == null)
            {
                msg.result = 1;
                NetManager.Send(cs, msg);
                return;
            }
            Player player = new Player(cs);
            player.id = msg.id;
            player.data = playerData;
            PlayerManager.AddPlayer(msg.id, player);
            cs.player = player;
            msg.result = 0;

            NetManager.Send(cs, msg);
        }
    }
}
