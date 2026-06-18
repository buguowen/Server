using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Scripts.logic
{
    class PlayerManager
    {
        public static Dictionary<string, Player> players = new Dictionary<string, Player>();

        public static bool isOnline(string id)
        {
            return players.ContainsKey(id);
        }
        public static Player GetPlayer(string id)
        {
            if(isOnline(id))
            {
                return players[id];
            }
            return null;
        }
        public static void AddPlayer(string id, Player player)
        {
            players.Add(id, player);
        }
        public static void RemovePlayer(string id)
        {
            players.Remove(id);
        }
    }
}
