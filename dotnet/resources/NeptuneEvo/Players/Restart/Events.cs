using System.Linq;
using GTANetworkAPI;
using NeptuneEvo.Handles;
using Calamity.SDK;

namespace NeptuneEvo.Players.Restart
{
    public class Events : Script
    {
       [RemoteEvent("restart.add")]
      public void Add(ExtPlayer player, string text)
        {
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Чат отключён , ваше сообщение - {text}", 3000);
        }
    }
}