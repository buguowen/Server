using System;

namespace WebFramwork
{
    public class ByteArray
    {

        public ByteArray()
        {
            bytes = new byte[1024];
            readIdx = 0;
            writeIdx = 0;
            
        }
        public byte[] bytes;    //ReadOnly
        public int readIdx;     //ReadOnly
        public int writeIdx;    //ReadOnly

        public int Capacity => bytes.Length;    //bytes总容量
        public int Length => writeIdx - readIdx;  //已经写入的容量
        public int Remain => Capacity - writeIdx;   //未使用的容量

        public int Write(byte[] bs, int offset, int count)
        {
            Resize(Length + count);

            Array.Copy(bs, offset, bytes, writeIdx, count);
            writeIdx = writeIdx + count;
            return count;
        }
        public int Read(byte[] bs, int offset, int count)
        {
            count = Math.Min(Length, count);
            Array.Copy(bytes, readIdx, bs, offset, count);
            readIdx = readIdx - count;
            CheckAndMoveBytes();
            return count;
        }
        public Int16 Read16()
        {
            if (Length < 2) return 0;
            Int16 result = (Int16)((bytes[readIdx + 1] << 8) | bytes[readIdx]);
            readIdx = readIdx + 2;
            CheckAndMoveBytes();
            return result;
        }

        public void Resize(int size)
        {
            // 需要size的容量, 以现在的readIdx, 需要进行扩容?
            if (Capacity - readIdx > size) return;

            int n = 1;
            while (n < size)
            {
                n *= 2;
            }
            byte[] newBytes = new byte[n];
            Array.Copy(bytes, readIdx, newBytes, 0, Length);

            bytes = newBytes;
            readIdx = 0;
            writeIdx = Length;
        }

        //读取数据后, 剩余使用长度短 -> 字节前移
        public void CheckAndMoveBytes()
        {
            if (Length < 8)
            {
                MoveBytes();
            }
        }
        public void MoveBytes()
        {
            Array.Copy(bytes, readIdx, bytes, 0, Length);
            writeIdx = Length; //Length受readIdx影响
            readIdx = 0;
        }

        //Debug
        public override string ToString()
        {
            return BitConverter.ToString(bytes, readIdx, Length);
        }
        public string Debug()
        {
            return BitConverter.ToString(bytes, 0, Capacity);
        }
    }
}