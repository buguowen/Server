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
    class RoomManager
    {
        private static int maxId;
        public static Dictionary<int, Room> rooms = new Dictionary<int, Room>();

        public static void Update()
        {
            foreach(Room room in rooms.Values)
            {
                room.Update();
            }
        }
        public static Room GetRoom(int id)
        {
            if (!rooms.ContainsKey(id)) return null;
            return rooms[id];
        }
        public static Room AddRoom()
        {
            ++maxId;

            Room room = new Room();
            room.id = maxId;

            rooms.Add(room.id, room);
            return room;
        }
        public static bool RemoveRoom(int id)
        {
            rooms.Remove(id);
            return true;
        }

        public static MsgBase ToMsg()
        {
            int count = rooms.Count;
            RoomInfo[] roomInfos = new RoomInfo[count];
            int i = 0;
            foreach (Room room in rooms.Values)
            {
                RoomInfo roomInfo = new RoomInfo();

                roomInfo.id = room.id;
                roomInfo.count = room.playerDic.Count;
                roomInfo.status = (int)room.status;

                roomInfos[i] = roomInfo;
                ++i;
            }
            MsgGetRoomList msg = new MsgGetRoomList(roomInfos);
            return msg;
        }
    }
}
