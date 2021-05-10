using Rocket.Core.Plugins;
using System;
using System.Collections.Generic;
using Logger = Rocket.Core.Logging.Logger;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Rocket.Unturned.Player;
using Rocket.API.Collections;
using Rocket.Unturned.Chat;
using System.Collections;
using Rocket.Core;
using Rocket.API;
using Rocket.Unturned.Events;
using SDG.Unturned;
using Steamworks;
using fr34kyn01535.Uconomy;

namespace SDBetSystem
{
    public class Plugin : RocketPlugin<Config>
    {
        public static Plugin Instance;
        public static int timer;
        public static bool isGame = false;
        public static Coroutine Rutina = null;
        public int CurrentInt = 0;
        public static List<GamePlayer> Players;

        public class GamePlayer
        {
            public ulong player;
            public string type;
            public int select;
            public int money;
        }

        public override TranslationList DefaultTranslations
        {
            get
            {
                return new TranslationList
                {
                    {"maxbet", "You already have maximum bet. Use /bet clear to clear all bets"},
                    {"nomoney", "You don't have enouge money"},
                    {"soonstart", "{0}s to start..."},
                    {"play", "Rouletting..."},
                    {"error", "It must be number and higher 0"},
                    {"lose", "Your bet lose and you lose {0}$"},
                    {"win", "Your bet win and you get {0}$"},
                    {"player", "{0} {1}{2} "},
                    {"noone", "Here no players who bet somethink"},
                    {"lowmoney", "Your bet must be higher than 0"},
                };
            }
        }

        protected override void Load()
        {
            Instance = this;
            Logger.Log("------------------------------------------------------------", System.ConsoleColor.Blue);
            Logger.Log("|                                                          |", System.ConsoleColor.Blue);
            Logger.Log("|                       Order Plugin                       |", System.ConsoleColor.Blue);
            Logger.Log("|                      SodaDevs: Bet                       |", System.ConsoleColor.Blue);
            Logger.Log("|                        RocketMod                         |", System.ConsoleColor.Blue);
            Logger.Log("|                                                          |", System.ConsoleColor.Blue);
            Logger.Log("------------------------------------------------------------", System.ConsoleColor.Blue);
            Logger.Log("Version: " + Assembly.GetName().Version, System.ConsoleColor.Blue);
            EffectManager.onEffectButtonClicked += onButton;
            EffectManager.onEffectTextCommitted += onText;
            StartWaiter();
            
        }

        private void onText(Player player, string buttonName, string text)
        {
            UnturnedPlayer UP = UnturnedPlayer.FromPlayer(player);
            BetComponent component = UP.GetComponent<BetComponent>();
            if (buttonName == "beti_number")
            {
                try
                {
                    component.num = Convert.ToInt32(text);
                }
                catch
                {
                    component.num = 0;
                    UnturnedChat.Say(UP, Translate("error"), true);
                }
            }
            if (buttonName == "beti_money")
            {
                try
                {
                    component.money = Convert.ToInt32(text);
                }
                catch
                {
                    component.money = 0;
                    UnturnedChat.Say(UP, Translate("error"), true);
                }
            }
        }

        private void onButton(Player player, string buttonName)
        {
            UnturnedPlayer UP = UnturnedPlayer.FromPlayer(player);
            BetComponent component = UP.GetComponent<BetComponent>();
            if (buttonName == "bet_exit")
            {
                EffectManager.askEffectClearByID(Instance.Configuration.Instance.UI, Provider.findTransportConnection(UP.CSteamID));
                player.setPluginWidgetFlag(EPluginWidgetFlags.Modal, false);
                UP.GetComponent<BetComponent>().num = 0;
            }
            if (buttonName == "bet_black")
            {
                if (Players.FindAll(x => x.player == UP.CSteamID.m_SteamID).Count >= Instance.Configuration.Instance.MaxBets || isGame == true)
                {
                    UnturnedChat.Say(UP, Translate("maxbet"), true);
                    return;
                }
                if (Uconomy.Instance.Database.GetBalance(UP.CSteamID.m_SteamID.ToString()) < component.money)
                {
                    UnturnedChat.Say(UP, Translate("nomoney"), true);
                    return;
                }
                if (component.money <= 0)
                {
                    UnturnedChat.Say(UP, Translate("lowmoney"), true);
                    return;
                }
                Uconomy.Instance.Database.IncreaseBalance(UP.CSteamID.m_SteamID.ToString(), -component.money);
                Players.Add(new GamePlayer {
                    player = UP.CSteamID.m_SteamID,
                    select = 0,
                    type = "black",
                    money = component.money
                });
                UpdateUI();
            }
            if (buttonName == "bet_red")
            {
                if (Players.FindAll(x => x.player == UP.CSteamID.m_SteamID).Count >= Instance.Configuration.Instance.MaxBets || isGame == true)
                {
                    UnturnedChat.Say(UP, Translate("maxbet"), true);
                    return;
                }
                if (Uconomy.Instance.Database.GetBalance(UP.CSteamID.m_SteamID.ToString()) < component.money)
                {
                    UnturnedChat.Say(UP, Translate("nomoney"), true);
                    return;
                }
                if (component.money <= 0)
                {
                    UnturnedChat.Say(UP, Translate("lowmoney"), true);
                    return;
                }
                Uconomy.Instance.Database.IncreaseBalance(UP.CSteamID.m_SteamID.ToString(), -component.money);
                Players.Add(new GamePlayer
                {
                    player = UP.CSteamID.m_SteamID,
                    select = 0,
                    type = "red",
                    money = component.money
                });
                UpdateUI();
            }
            if (buttonName == "bet_number")
            {
                if (Players.FindAll(x => x.player == UP.CSteamID.m_SteamID).Count >= Instance.Configuration.Instance.MaxBets || isGame == true)
                {
                    UnturnedChat.Say(UP, Translate("maxbet"), true);
                    return;
                }
                if (Uconomy.Instance.Database.GetBalance(UP.CSteamID.m_SteamID.ToString()) < component.money)
                {
                    UnturnedChat.Say(UP, Translate("nomoney"), true);
                    return;
                }
                if (component.money <= 0)
                {
                    UnturnedChat.Say(UP, Translate("lowmoney"), true);
                    return;
                }
                Uconomy.Instance.Database.IncreaseBalance(UP.CSteamID.m_SteamID.ToString(), -component.money);
                Players.Add(new GamePlayer
                {
                    player = UP.CSteamID.m_SteamID,
                    select = UP.GetComponent<BetComponent>().num,
                    type = "number",
                    money = component.money
                });
                UpdateUI();
            }
            if (buttonName == "bet_even")
            {
                if (Players.FindAll(x => x.player == UP.CSteamID.m_SteamID).Count >= Instance.Configuration.Instance.MaxBets || isGame == true)
                {
                    UnturnedChat.Say(UP, Translate("maxbet"), true);
                    return;
                }
                if (Uconomy.Instance.Database.GetBalance(UP.CSteamID.m_SteamID.ToString()) < component.money)
                {
                    UnturnedChat.Say(UP, Translate("nomoney"), true);
                    return;
                }
                if (component.money <= 0)
                {
                    UnturnedChat.Say(UP, Translate("lowmoney"), true);
                    return;
                }
                Uconomy.Instance.Database.IncreaseBalance(UP.CSteamID.m_SteamID.ToString(), -component.money);
                Players.Add(new GamePlayer
                {
                    player = UP.CSteamID.m_SteamID,
                    select = 0,
                    type = "even",
                    money = component.money
                });
                UpdateUI();
            }
            if (buttonName == "bet_neven")
            {
                if (Players.FindAll(x => x.player == UP.CSteamID.m_SteamID).Count >= Instance.Configuration.Instance.MaxBets || isGame == true)
                {
                    UnturnedChat.Say(UP, Translate("maxbet"), true);
                    return;
                }
                if (Uconomy.Instance.Database.GetBalance(UP.CSteamID.m_SteamID.ToString()) < component.money)
                {
                    UnturnedChat.Say(UP, Translate("nomoney"), true);
                    return;
                }
                if (component.money <= 0)
                {
                    UnturnedChat.Say(UP, Translate("lowmoney"), true);
                    return;
                }
                Uconomy.Instance.Database.IncreaseBalance(UP.CSteamID.m_SteamID.ToString(), -component.money);
                Players.Add(new GamePlayer
                {
                    player = UP.CSteamID.m_SteamID,
                    select = 0,
                    type = "neven",
                    money = component.money
                });
                UpdateUI();
            }
            if (buttonName == "bet_1/3")
            {
                if (Players.FindAll(x => x.player == UP.CSteamID.m_SteamID).Count >= Instance.Configuration.Instance.MaxBets || isGame == true)
                {
                    UnturnedChat.Say(UP, Translate("maxbet"), true);
                    return;
                }
                if (Uconomy.Instance.Database.GetBalance(UP.CSteamID.m_SteamID.ToString()) < component.money)
                {
                    UnturnedChat.Say(UP, Translate("nomoney"), true);
                    return;
                }
                if (component.money <= 0)
                {
                    UnturnedChat.Say(UP, Translate("lowmoney"), true);
                    return;
                }
                Uconomy.Instance.Database.IncreaseBalance(UP.CSteamID.m_SteamID.ToString(), -component.money);
                Players.Add(new GamePlayer
                {
                    player = UP.CSteamID.m_SteamID,
                    select = 0,
                    type = "1/3",
                    money = component.money
                });
                UpdateUI();
            }
            if (buttonName == "bet_2/3")
            {
                if (Players.FindAll(x => x.player == UP.CSteamID.m_SteamID).Count >= Instance.Configuration.Instance.MaxBets || isGame == true)
                {
                    UnturnedChat.Say(UP, Translate("maxbet"), true);
                    return;
                }
                if (Uconomy.Instance.Database.GetBalance(UP.CSteamID.m_SteamID.ToString()) < component.money)
                {
                    UnturnedChat.Say(UP, Translate("nomoney"), true);
                    return;
                }
                if (component.money <= 0)
                {
                    UnturnedChat.Say(UP, Translate("lowmoney"), true);
                    return;
                }
                Uconomy.Instance.Database.IncreaseBalance(UP.CSteamID.m_SteamID.ToString(), -component.money);
                Players.Add(new GamePlayer
                {
                    player = UP.CSteamID.m_SteamID,
                    select = 0,
                    type = "2/3",
                    money = component.money
                });
                UpdateUI();
            }
            if (buttonName == "bet_3/3")
            {
                if (Players.FindAll(x => x.player == UP.CSteamID.m_SteamID).Count >= Instance.Configuration.Instance.MaxBets || isGame == true)
                {
                    UnturnedChat.Say(UP, Translate("maxbet"), true);
                    return;
                }
                if (Uconomy.Instance.Database.GetBalance(UP.CSteamID.m_SteamID.ToString()) < component.money)
                {
                    UnturnedChat.Say(UP, Translate("nomoney"), true);
                    return;
                }
                if (component.money <= 0)
                {
                    UnturnedChat.Say(UP, Translate("lowmoney"), true);
                    return;
                }
                Uconomy.Instance.Database.IncreaseBalance(UP.CSteamID.m_SteamID.ToString(), -component.money);
                Players.Add(new GamePlayer
                {
                    player = UP.CSteamID.m_SteamID,
                    select = 0,
                    type = "3/3",
                    money = component.money
                });
                UpdateUI();
            }
        }

        public void StartWaiter()
        {
            if (Rutina != null) StopCoroutine(Rutina);
            isGame = false;
            Players = new List<GamePlayer>();
            UpdateUI();
            System.Random random = new System.Random();
            timer = Instance.Configuration.Instance.time;
            isGame = false;
            Rutina = StartCoroutine(Waiter());
        }

        public void UpdateUI()
        {
            string text = "";
            if (Players.Count <= 0) { text = Translate("noone"); }
            foreach (GamePlayer player in Players)
            {
                string m = "x";
                if (player.type == "red" || player.type == "black") m += Instance.Configuration.Instance.BlackRed.ToString();
                else
                if (player.type == "even" || player.type == "neven") m += Instance.Configuration.Instance.EvenOrNot.ToString();
                else
                if (player.type == "1/3" || player.type == "2/3" || player.type == "3/3") m += Instance.Configuration.Instance.OneOfTree.ToString();
                else
                if (player.type == "number" && player.select != 0) m += Instance.Configuration.Instance.Number.ToString();
                else m += Instance.Configuration.Instance.Zero.ToString();
                text = text + Translate("player", UnturnedPlayer.FromCSteamID(new CSteamID(player.player)).DisplayName, player.money, m) + "\n";
            }
            if (Provider.clients.Count > 0)
                foreach (SteamPlayer player in Provider.clients)
                    EffectManager.sendUIEffectText(22, Provider.findTransportConnection(player.playerID.steamID), true, "bet_players", text);
        }

        IEnumerator Waiter()
        {
            while (timer > 0)
            {
                timer--;
                if (Provider.clients.Count > 0)
                    foreach (SteamPlayer player in Provider.clients)
                        EffectManager.sendUIEffectText(22, Provider.findTransportConnection(player.playerID.steamID), true, "bet_time", Translate("soonstart", timer));
                yield return new WaitForSeconds(1f); 
            }
            StartGame();
        }

        IEnumerator Gaming()
        {
            isGame = true;
            if (Provider.clients.Count > 0)
                foreach (SteamPlayer player in Provider.clients)
                    EffectManager.sendUIEffectText(22, Provider.findTransportConnection(player.playerID.steamID), true, "bet_time", Translate("play", timer));
            while (timer > 0)
            {
                timer--;
                GenerateCircle();
                if (timer <= 3)
                    yield return new WaitForSeconds(2f);
                else if (timer > 3 && timer <= 8)
                    yield return new WaitForSeconds(1f);
                else
                    yield return new WaitForSeconds(0.5f);
            }
            if (Players.Count > 0)
            {
                foreach (GamePlayer player in Players)
                {
                    bool isWin = false;
                    if (player.type == "number" && player.select == CurrentInt && CurrentInt != 0)
                    {
                        Uconomy.Instance.Database.IncreaseBalance(player.player.ToString(), player.money * (decimal)Instance.Configuration.Instance.Number);
                        UnturnedChat.Say(new CSteamID(player.player), Translate("win", player.money * (decimal)Instance.Configuration.Instance.Number), true);
                        isWin = true;
                    }
                    if (player.type == "number" && player.select == CurrentInt && CurrentInt == 0)
                    {
                        Uconomy.Instance.Database.IncreaseBalance(player.player.ToString(), player.money * (decimal)Instance.Configuration.Instance.Zero);
                        UnturnedChat.Say(new CSteamID(player.player), Translate("win", player.money * (decimal)Instance.Configuration.Instance.Zero), true);
                        isWin = true;
                    }
                    if ((player.type == "red") && CurrentInt % 2 == 1)
                    {
                        Uconomy.Instance.Database.IncreaseBalance(player.player.ToString(), player.money * (decimal)Instance.Configuration.Instance.BlackRed);
                        UnturnedChat.Say(new CSteamID(player.player), Translate("win", player.money * (decimal)Instance.Configuration.Instance.BlackRed), true);
                        isWin = true;
                    }
                    if ((player.type == "neven") && CurrentInt % 2 == 1)
                    {
                        Uconomy.Instance.Database.IncreaseBalance(player.player.ToString(), player.money * (decimal)Instance.Configuration.Instance.EvenOrNot);
                        UnturnedChat.Say(new CSteamID(player.player), Translate("win", player.money * (decimal)Instance.Configuration.Instance.EvenOrNot), true);
                        isWin = true;
                    }
                    if ((player.type == "black") && CurrentInt % 2 == 0 && CurrentInt != 0)
                    {
                        Uconomy.Instance.Database.IncreaseBalance(player.player.ToString(), player.money * (decimal)Instance.Configuration.Instance.BlackRed);
                        UnturnedChat.Say(new CSteamID(player.player), Translate("win", player.money * (decimal)Instance.Configuration.Instance.BlackRed), true);
                        isWin = true;
                    }
                    if ((player.type == "even") && CurrentInt % 2 == 0)
                    {
                        Uconomy.Instance.Database.IncreaseBalance(player.player.ToString(), player.money * (decimal)Instance.Configuration.Instance.EvenOrNot);
                        UnturnedChat.Say(new CSteamID(player.player), Translate("win", player.money * (decimal)Instance.Configuration.Instance.EvenOrNot), true);
                        isWin = true;
                    }
                    if ((player.type == "1/3") && CurrentInt % 3 == 1)
                    {
                        Uconomy.Instance.Database.IncreaseBalance(player.player.ToString(), player.money * (decimal)Instance.Configuration.Instance.OneOfTree);
                        UnturnedChat.Say(new CSteamID(player.player), Translate("win", player.money * (decimal)Instance.Configuration.Instance.OneOfTree), true);
                        isWin = true;
                    }
                    if ((player.type == "2/3") && CurrentInt % 3 == 2)
                    {
                        Uconomy.Instance.Database.IncreaseBalance(player.player.ToString(), player.money * (decimal)Instance.Configuration.Instance.OneOfTree);
                        UnturnedChat.Say(new CSteamID(player.player), Translate("win", player.money * (decimal)Instance.Configuration.Instance.OneOfTree), true);
                        isWin = true;
                    }
                    if ((player.type == "3/3") && CurrentInt % 3 == 0)
                    {
                        Uconomy.Instance.Database.IncreaseBalance(player.player.ToString(), player.money * (decimal)Instance.Configuration.Instance.OneOfTree);
                        UnturnedChat.Say(new CSteamID(player.player), Translate("win", player.money * (decimal)Instance.Configuration.Instance.OneOfTree), true);
                        isWin = true;
                    }
                    if (!isWin) UnturnedChat.Say(new CSteamID(player.player), Translate("lose", player.money), true);
                }
            }
            StartWaiter();
        }

        private void GenerateCircle()
        {
            CurrentInt = new System.Random().Next(0, 100);
            if (CurrentInt == 0)
            {
                if (Provider.clients.Count > 0)
                    foreach (SteamPlayer player in Provider.clients)
                    {
                        EffectManager.sendUIEffectVisibility(22, Provider.findTransportConnection(player.playerID.steamID), true, "beta_green", true);
                        EffectManager.sendUIEffectVisibility(22, Provider.findTransportConnection(player.playerID.steamID), true, "beta_red", false);
                        EffectManager.sendUIEffectVisibility(22, Provider.findTransportConnection(player.playerID.steamID), true, "beta_black", false);
                    }
            }
            else
            if (CurrentInt % 2 == 0)
            {
                if (Provider.clients.Count > 0)
                    foreach (SteamPlayer player in Provider.clients)
                    {
                        EffectManager.sendUIEffectVisibility(22, Provider.findTransportConnection(player.playerID.steamID), true, "beta_black", true);
                        EffectManager.sendUIEffectVisibility(22, Provider.findTransportConnection(player.playerID.steamID), true, "beta_red", false);
                        EffectManager.sendUIEffectVisibility(22, Provider.findTransportConnection(player.playerID.steamID), true, "beta_green", false);
                    }
            }
            else
            {
                if (Provider.clients.Count > 0)
                    foreach (SteamPlayer player in Provider.clients)
                    {
                        EffectManager.sendUIEffectVisibility(22, Provider.findTransportConnection(player.playerID.steamID), true, "beta_red", true);
                        EffectManager.sendUIEffectVisibility(22, Provider.findTransportConnection(player.playerID.steamID), true, "beta_black", false);
                        EffectManager.sendUIEffectVisibility(22, Provider.findTransportConnection(player.playerID.steamID), true, "beta_green", false);
                    }
            }
            if (Provider.clients.Count > 0)
                foreach (SteamPlayer player in Provider.clients)
                    EffectManager.sendUIEffectText(22, Provider.findTransportConnection(player.playerID.steamID), true, "bet_num", CurrentInt.ToString());
        }

        public void StartGame()
        {
            try
            {
                if (Rutina != null) StopCoroutine(Rutina);
                timer = 25;
                Rutina = StartCoroutine(Gaming());
            }
            catch
            {
                StartWaiter();
            }
        }
    }


    public class BetComponent : UnturnedPlayerComponent
    {
        protected override void Load()
        {
            this.num = 0;
            this.money = 0;
        }
        public int num;
        public int money;
    }
}
