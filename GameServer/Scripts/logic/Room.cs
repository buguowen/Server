using GameServer.Scripts.net;
using GameServer.Scripts.proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebFramwork;
using WebProto;

namespace GameServer.Scripts.logic
{
    class Room
    {
        public enum Status
        {
            PREPARE = 0,
            FIGHT = 1
        }

        private static float[,,] birthConfig = new float[2, 3, 6]{
            {
                {-85.8f, -20.41969f, -33.8f, 0, 24.9f, 0f },
                {-49.9f, -20.41969f, -61.4f, 0, 21.4f, 0f },
                { -6.2f, -20.41969f, -70.7f, 0, 21.9f, 0f}
            },
            {
                {150f, -20.41969f, 178.9f, 0, -156.8f, 0f},
                {105f, -20.41969f, 216.5f, 0, -156.8f, 0f},
                {52.0f,-20.41969f, 239.2f, 0, -156.8f, 0f}
            }
        };

        public int id = 0;
        public int maxPlayer = 6;
        public Dictionary<string, bool> playerDic = new Dictionary<string, bool>();
        public string ownerId = "";
        public Status status = Status.PREPARE;

        private long lastJudgeTime;
        public void Update()
        {
            if (status != Status.FIGHT) return;
            if (NetManager.GetTimeStamp() - lastJudgeTime < 10f) return;

            lastJudgeTime = NetManager.GetTimeStamp();
            int winCamp = Judgement()-1;
            if (winCamp == -1) return;

            status = Status.PREPARE;
            foreach(string id in playerDic.Keys)
            {
                Player player = PlayerManager.GetPlayer(id);
                if (player.camp == winCamp) player.data.win++;
                else player.data.lose++;
            }

            MsgBattleResult msg = new MsgBattleResult();
            msg.winCamp = winCamp;
            BroadCast(msg);
        }
        public bool AddPlayer(string playerId)
        {
            Player player = PlayerManager.GetPlayer(playerId);
            if (player == null)
            {
                Console.WriteLine("[Room.AddPlayer] fail: player is null.");
                return false;
            }
            if(playerDic.Count >= maxPlayer)
            {
                Console.WriteLine("[Room.AddPlayer] fail: count max");
                return false;
            }
            if(status != Status.PREPARE)
            {
                Console.WriteLine("[Room.AddPlayer] fail: status isnt prepare");
                return false;
            }
            if(playerDic.ContainsKey(playerId))
            {
                Console.WriteLine("[Room.AddPlayer] fail: player has existed");
                return false;
            }

            playerDic[playerId] = true;
            player.camp = SwitchCamp();
            player.roomId = this.id;

            if(ownerId == "")
            {
                ownerId = playerId;
            }

            BroadCast(ToMsg());

            return true;


        }
        public bool RemovePlayer(string playerId)
        {
            if(!playerDic.ContainsKey(playerId))
            {
                Console.WriteLine("[Room.RemovePlayer] fail: player not exists");
                return false;
            }

            playerDic.Remove(playerId);
            Player player = PlayerManager.GetPlayer(playerId);
            player.roomId = -1;
            player.camp = 0;

            if (isOwner(playerId))
            {
                ownerId = SwitchOwner();
            }

            if(status == Status.FIGHT)
            {
                player.data.lose++;
                MsgLeaveBattle msg = new MsgLeaveBattle();
                msg.id = player.id;
                BroadCast(msg);
            }

            if(playerDic.Count == 0)
            {
                RoomManager.RemoveRoom(this.id);
            }

            BroadCast(ToMsg());
            return true;

        }
        public bool CanStartBattle()
        {
            if (status != Status.PREPARE)
            {
                Console.WriteLine($"[CanStartBattle Fail] Room status is {status}, not PREPARE");
                return false;
            }

            int count1 = 0;
            int count2 = 0;
            foreach(string id in playerDic.Keys)
            {
                Player player = PlayerManager.GetPlayer(id);
                if (player == null)
                {
                    Console.WriteLine($"[CanStartBattle Warning] Player {id} is null in PlayerManager");
                    continue;
                }
                if (player.camp == 1)
                    count1++;
                else
                    count2++;
            }
            Console.WriteLine($"[CanStartBattle] Player camps count -> Camp 1: {count1}, Camp 0 (or other): {count2}");
            if (count1 < 1 || count2 < 1)
            {
                Console.WriteLine("[CanStartBattle Fail] Both camps must have at least 1 player");
                return false;
            }

            return true;
        }
        public TankInfo PlayerToTank(Player player)
        {
            TankInfo tankInfo = new TankInfo();
            tankInfo.camp = player.camp;
            tankInfo.id = player.id;
            tankInfo.hp = player.hp;

            tankInfo.x = player.x;
            tankInfo.y = player.y;
            tankInfo.z = player.z;
            tankInfo.ex = player.ex;
            tankInfo.ey = player.ey;
            tankInfo.ez = player.ez;

            return tankInfo;
        }
        public bool StartBattle()
        {
            try
            {
                if(!CanStartBattle())
                {
                    return false;
                }

                status = Status.FIGHT;
                ResetPlayers();

                MsgEnterBattle msg = new MsgEnterBattle();
                msg.mapId = 1;
                msg.tankInfos = new TankInfo[playerDic.Count];
                int i = 0;
                foreach(string id in playerDic.Keys)
                {
                    Player player = PlayerManager.GetPlayer(id);
                    msg.tankInfos[i] = PlayerToTank(player);
                    i++;
                }
                BroadCast(msg);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[StartBattle Exception] {ex}");
                return false;
            }
        }
        public bool isDie(Player player)
        {
            return player.hp <= 0;
        }
        public int Judgement()
        {
            int count1 = 0;
            int count2 = 0;
            foreach(string id in playerDic.Keys)
            {
                Player player = PlayerManager.GetPlayer(id);
                if(!isDie(player))
                {
                    if (player.camp == 0) count1++;
                    if (player.camp == 1) count2++;
                }
            }

            if(count1 <= 0)
            {
                return 2;
            }
            else if(count2 <= 0)
            {
                return 1;
            }
            return 0;
        }
        public MsgBase ToMsg()
        {
            int count = playerDic.Count;
            PlayerInfo[] playerInfos = new PlayerInfo[count];

            int i = 0;
            foreach(string id in playerDic.Keys)
            {
                Player player = PlayerManager.GetPlayer(id);
                PlayerInfo playerInfo = new PlayerInfo();

                playerInfo.id = player.id;
                playerInfo.camp = player.camp;
                playerInfo.win = player.data.win;
                playerInfo.lose = player.data.lose;
                playerInfo.isOwner = 0;
                if (isOwner(player.id)) playerInfo.isOwner = 1;

                playerInfos[i] = playerInfo;
                ++i;
            }

            MsgGetRoomInfo msg = new MsgGetRoomInfo(playerInfos);
            return msg;
        }

        public void BroadCast(MsgBase msg)
        {
            foreach(string id in playerDic.Keys)
            {
                Player player = PlayerManager.GetPlayer(id);
                player.Send(msg);
            }
        }

        private string SwitchOwner()
        {
            foreach(string id in playerDic.Keys)
            {
                return id;
            }
            return "";
        }

        public bool isOwner(string playerId)
        {
            return ownerId == playerId;
        }

        private int SwitchCamp()
        {
            int count1 = 0;
            int count2 = 0;
            foreach(string id in playerDic.Keys)
            {
                Player player = PlayerManager.GetPlayer(id);
                if (player == null || player.roomId != this.id)
                {
                    continue;
                }
                if(player.camp == 0)
                {
                    ++count1;
                }
                else
                {
                    ++count2;
                }
            }

            if(count1 <= count2)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }
        private void SetBirthPos(Player player, int id)
        {
            int camp = player.camp;
            player.x = birthConfig[camp, id, 0];
            player.y = birthConfig[camp, id, 1];
            player.z = birthConfig[camp, id, 2];
            player.ex = birthConfig[camp, id, 3];
            player.ey = birthConfig[camp, id, 4];
            player.ez = birthConfig[camp, id, 5];
        }
        private void ResetPlayers()
        {
            int count1 = 0;
            int count2 = 0;
            foreach(string id in playerDic.Keys)
            {
                Player player = PlayerManager.GetPlayer(id);
                if(player.camp == 1)
                {
                    SetBirthPos(player, count1);
                    count1++;
                }
                else
                {
                    SetBirthPos(player, count2);
                    count2++;
                }
                player.hp = 100;
            }
        }
    }
}
