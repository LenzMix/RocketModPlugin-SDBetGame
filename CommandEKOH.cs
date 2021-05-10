using Rocket.API;
using Rocket.Unturned.Player;
using SDG.Unturned;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDBetSystem
{
    class CommandEKOH : IRocketCommand
	{
		public AllowedCaller AllowedCaller
		{
			get
			{
				return AllowedCaller.Player;
			}
		}

		public string Name
		{
			get
			{
				return "bet";
			}
		}

		public string Help
		{
			get
			{
				return "Open bet";
			}
		}

		public string Syntax
		{
			get
			{
				return "Usage: /bet <cleare>";
			}
		}

		public List<string> Aliases
		{
			get
			{
				return new List<string>
				{
					"bet"
				};
			}
		}

		public List<string> Permissions
		{
			get
			{
				return new List<string>
				{
					"bet"
				};
			}
		}

		public void Execute(IRocketPlayer caller, string[] command)
		{
			UnturnedPlayer player = (UnturnedPlayer)caller;
            if (command.Length <= 0)
            {
				EffectManager.sendUIEffect(Plugin.Instance.Configuration.Instance.UI, 22, Provider.findTransportConnection(player.CSteamID), true);
				Plugin.Instance.UpdateUI();
				player.Player.setPluginWidgetFlag(EPluginWidgetFlags.Modal, true);
            }
            else
				if (command[0] == "clear")
            {
				Plugin.Players.RemoveAll(x => x.player == player.CSteamID.m_SteamID);
				Plugin.Instance.UpdateUI();
            }
		}

        private void OpenUI()
        {
            throw new NotImplementedException();
        }
    }
}