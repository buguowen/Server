using System;
using System.Text.RegularExpressions;
using GameServer.Scripts.logic;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;

namespace GameServer.db
{
    public static class DbManager
    {
        public static MySqlConnection mysql;

        public static bool Connect(string db, string ip, int port, string user, string pw)
        {
            mysql = new MySqlConnection();
            string s = string.Format("database={0}; Data Source = {1}; port={2}; User Id={3}; Password={4}", db, ip, port, user, pw);
            mysql.ConnectionString = s;
            try
            {
                mysql.Open();
                Console.WriteLine("[数据库]connect success");
                return true;
            }
            catch(Exception e)
            {
                Console.WriteLine("[数据库]connect fail: " + e.Message);
                return false;
            }
        }

        private static bool IsSafeString(string str)
        {
            return !Regex.IsMatch(str, @"[-|;|,|\/|\(|\)|\[|\]|\}|\{|%|@|\*|!|\']");
        }

        public static bool IsAccountExist(string id)
        {
            if(!IsSafeString(id))
            {
                return false;
            }

            string s = string.Format("select * from account where id='{0}';", id);
            try
            {
                MySqlCommand cmd = new MySqlCommand(s, mysql);
                MySqlDataReader dataReader = cmd.ExecuteReader();
                bool hasRows = dataReader.HasRows;
                dataReader.Close();
                return hasRows;
            }
            catch(Exception e)
            {
                Console.WriteLine("[数据库] IsAccountExist err: " + e.Message);
                return false;
            }
        }

        public static bool Register(string id, string pw)
        {
            if(!IsSafeString(id))
            {
                Console.WriteLine("[数据库] Register fail: id not safe");
                return false;
            }
            if(!IsSafeString(pw))
            {
                Console.WriteLine("[数据库] Register fail: pw not safe");
                return false;
            }
            if(IsAccountExist(id))
            {
                Console.WriteLine("[数据库] Register fail: id exist");
                return false;
            }

            string sql = string.Format("insert into account set id='{0}',pw='{1}';", id, pw);
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, mysql);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch(Exception e)
            {
                Console.WriteLine("[数据库] Register fail: " + e.Message);
                return false;
            }
        }

        public static bool CreatePlayer(string id)
        {
            if(!DbManager.IsSafeString(id))
            {
                Console.WriteLine("[数据库] CreatePlayer fail: id not safe");
                return false;
            }
            PlayerData playerData = new PlayerData();
            string data = JsonConvert.SerializeObject(playerData);
            string sql = string.Format("insert into player set id='{0}',data='{1}'",id,data);
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, mysql);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine("[数据库] CreatePlayer Error: " + ex.Message);
                return false;
            }

        }

        public static bool CheckPassword(string id, string pw)
        {
            if(!IsSafeString(id))
            {
                Console.WriteLine("[数据库] CheckPassword fail: id not safe");
                return false;
            }
            if (!IsSafeString(pw))
            {
                Console.WriteLine("[数据库] CheckPassword fail: pw not safe");
                return false;
            }

            string sql = string.Format("select * from account where id='{0}' and pw='{1}';", id, pw);
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, mysql);
                MySqlDataReader dataReader = cmd.ExecuteReader();
                bool hasRows = dataReader.HasRows;
                dataReader.Close();
                return hasRows;
            }
            catch(Exception e)
            {
                Console.WriteLine("[数据库] CheckPassword Error: " + e.Message);
                return false;
            }
        }
        
        public static PlayerData GetPlayerData(string id)
        {
            if(!IsSafeString(id))
            {
                Console.WriteLine("[数据库] GetPlayerData fail: id not safe");
                return null;
            }

            string sql = string.Format("select * from player where id='{0}';", id);
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, mysql);
                MySqlDataReader dataReader = cmd.ExecuteReader();
                if(!dataReader.HasRows)
                {
                    dataReader.Close();
                    return null;
                }
                dataReader.Read();
                string data = dataReader.GetString("data");
                PlayerData playerData = JsonConvert.DeserializeObject<PlayerData>(data);
                dataReader.Close();
                return playerData;
            }
            catch(Exception e)
            {
                Console.WriteLine("[数据库] GetPlayerData Error: "+e.Message);
                return null;
            }
        }

        public static bool UpdatePlayerData(string id, PlayerData playerData)
        {
            string data = JsonConvert.SerializeObject(playerData);
            string sql = string.Format("update player set data='{0}' where id='{1}';", data, id);
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, mysql);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch(Exception e)
            {
                Console.WriteLine("[数据库] UpdatePlayerData Error: " + e.Message);
                return false;
            }
        }
    }
}
