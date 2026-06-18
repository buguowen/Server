using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebFramwork;

namespace WebProto
{
    public class MsgRegister : MsgBase
    {
        public MsgRegister()
        {
            protoName = "MsgRegister";
            id = string.Empty;
            pw = string.Empty;
            result = 0;
        }
        public string id;
        public string pw;
        public int result; // 0->Success | 1->Failure
    }
    public class MsgLogin : MsgBase
    {
        public MsgLogin()
        {
            protoName = "MsgLogin";
            id = string.Empty;
            pw = string.Empty;
            result = 0;
        }
        public string id;
        public string pw;
        public int result;
    }
    public class MsgKick : MsgBase
    {
        public MsgKick()
        {
            protoName = "MsgKick";
            reason = 0;
        }
        public int reason;  // 0->Shared Account
    }
}
