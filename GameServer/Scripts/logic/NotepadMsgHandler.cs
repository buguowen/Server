using GameServer.Scripts.net;
using WebFramwork;
using WebProto;

namespace GameServer.Scripts.logic
{
    public partial class MsgHandler
    {
        public static void MsgGetText(ClientState cs, MsgBase msgBase)
        {
            if (cs.player == null) return;
            MsgGetText msg = (MsgGetText)msgBase;
            msg.text = cs.player.data.text;
            cs.player.Send(msg);
        }
        public static void MsgSaveText(ClientState cs, MsgBase msgBase)
        {
            if (cs.player == null) return;
            MsgSaveText msg = (MsgSaveText)msgBase;
            cs.player.data.text = msg.text;
            cs.player.Send(msg);
        }
    }
}
