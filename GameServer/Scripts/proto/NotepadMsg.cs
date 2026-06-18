using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebFramwork;

namespace WebProto
{
    public class MsgGetText : MsgBase
    {
        public MsgGetText()
        {
            protoName = "MsgGetText";
            text = string.Empty;
        }
        public string text;
    }
    public class MsgSaveText : MsgBase
    {
        public MsgSaveText()
        {
            protoName = "MsgSaveText";
            text = string.Empty;
            result = 0;
        }
        public string text;
        public int result;  // 0->Success | 1->Text too long
    }

}
