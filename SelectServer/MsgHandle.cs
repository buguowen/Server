using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SelectServer
{
    class MsgHandle
    {
        //Enter
        public static void MsgEnter(ClientState state, string args)
        {
            // 解析 - 存储 - 广播
            Console.WriteLine("MsgEnter: " + args);

            string[] split = args.Split(',');
            string desc = split[0];
            float x = float.Parse(split[1]);
            float y = float.Parse(split[2]);
            float z = float.Parse(split[3]);
            float eulY = float.Parse(split[4]);

            state.x = x;
            state.y = y;
            state.z = z;
            state.eulY = eulY;

            string sendStr = "Enter|" + args;
            foreach(ClientState s in Program.clients.Values)
            {
                byte[] sendBytes = System.Text.Encoding.Default.GetBytes(sendStr);
                s.socket.Send(sendBytes);
            }
        }
        //List
        public static void MsgList(ClientState state, string args)
        {
            Console.WriteLine("MsgList: " + args);

            //拼接字符串, 定向发送
            string sendStr = "List|";
            foreach(ClientState s in Program.clients.Values)
            {
                string desc = s.socket.RemoteEndPoint.ToString() + ",";
                string x = s.x.ToString() + ",";
                string y = s.y.ToString() + ",";
                string z = s.z.ToString() + ",";
                string eulY = s.eulY.ToString() + ",";
                string hp = s.hp.ToString() + ",";

                sendStr = sendStr + desc + x + y + z + eulY + hp;
            }
            byte[] sendBytes = System.Text.Encoding.Default.GetBytes(sendStr);
            state.socket.Send(sendBytes);
        }
        public static void MsgMove(ClientState state, string args)
        {
            string[] split = args.Split(',');
            string desc = split[0];
            float x = float.Parse(split[1]);
            float y = float.Parse(split[2]);
            float z = float.Parse(split[3]);

            state.x = x;
            state.y = y;
            state.z = z;

            string sendStr = "Move|" + args;
            byte[] sendBytes = System.Text.Encoding.Default.GetBytes(sendStr);
            foreach(ClientState s in Program.clients.Values)
            {
                s.socket.Send(sendBytes);
            }
        }
        public static void MsgAttack(ClientState state, string args)
        {
            string sendStr = "Attack|" + args;
            byte[] sendBytes = System.Text.Encoding.Default.GetBytes(sendStr);
            foreach(ClientState s in Program.clients.Values)
            {
                s.socket.Send(sendBytes);
            }
        }
        public static void MsgHit(ClientState state, string args)
        {
            string[] split = args.Split(',');
            string attDesc = split[0];
            string hitDesc = split[1];

            ClientState hitCS = null;
            foreach(ClientState cs in Program.clients.Values)
            {
                if(cs.socket.RemoteEndPoint.ToString() == hitDesc)
                {
                    hitCS = cs;
                }
            }
            if (hitCS == null) return;
            hitCS.hp -= 25;
            
            if(hitCS.hp<=0)
            {
                string sendStr = "Die|" + hitCS.socket.RemoteEndPoint.ToString();
                byte[] sendBytes = System.Text.Encoding.Default.GetBytes(sendStr);
                foreach(ClientState cs in Program.clients.Values)
                {
                    cs.socket.Send(sendBytes);
                }
            }
        }
    }
}
