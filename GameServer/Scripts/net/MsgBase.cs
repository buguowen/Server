using Newtonsoft.Json;
using System;
namespace WebFramwork
{
    public class MsgBase
    {
        public string protoName;

        // 协议内容
        // 编码: Object -> Json -> byte[]
        // 解码: byte[] -> Json -> Object
        public static byte[] Encode(MsgBase msg)
        {

            string json = JsonConvert.SerializeObject(msg);
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(json);
            return bytes;
        }
        public static MsgBase Decode(string protoName, byte[] bytes, int offset, int count)
        {
            string json = System.Text.Encoding.UTF8.GetString(bytes, offset, count);
            Type type = Type.GetType("WebProto." + protoName);
            MsgBase msg = (MsgBase)JsonConvert.DeserializeObject(json, type);
            return msg;
        }

        // 协议名: 协议名长度(2B) + 协议名
        // 编码: String -> byte[], 长度手动计算小端
        // 解码: byte[] -> String, 长度手动解码小端
        public static byte[] EncodeName(MsgBase msg)
        {
            byte[] nameBytes = System.Text.Encoding.UTF8.GetBytes(msg.protoName);
            Int16 len = (Int16)nameBytes.Length;

            byte[] bytes = new byte[len+2];
            bytes[0] = (byte)(len % 256);   // ?
            bytes[1] = (byte)(len / 256);   // ?
            Array.Copy(nameBytes, 0, bytes, 2, len);

            return bytes;
        }
        public static string DecodeName(byte[] bytes, int offset, out int count)
        {
            count = 0;
            if(offset + 2 > bytes.Length)
            {
                return "";
            }

            Int16 len = (Int16)(bytes[offset+1] << 8 | bytes[offset]);  // ?
            if(offset+len+2 > bytes.Length)
            {
                return "";
            }

            count = len + 2;
            string name = System.Text.Encoding.UTF8.GetString(bytes, offset+2, len);

            return name;
        }
    }
}