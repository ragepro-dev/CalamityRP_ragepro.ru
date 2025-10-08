using GTANetworkAPI;
using System;

namespace Calamity.SDK
{
    /// <summary>
    /// 
    /// </summary>
    public enum NotifyType
    {
        /// <summary>
        /// 
        /// </summary>
        Alert,
        /// <summary>
        /// 
        /// </summary>
        Error,
        /// <summary>
        /// 
        /// </summary>
        Success,
        /// <summary>
        /// 
        /// </summary>
        Info,
        /// <summary>
        /// 
        /// </summary>
        Warning
    }
    /// <summary>
    /// 
    /// </summary>
    public enum NotifyPosition
    {
        /// <summary>
        /// 
        /// </summary>
        Top,
        /// <summary>
        /// 
        /// </summary>
        TopLeft,
        /// <summary>
        /// 
        /// </summary>
        TopCenter,
        /// <summary>
        /// 
        /// </summary>
        TopRight,
        /// <summary>
        /// 
        /// </summary>
        Center,
        /// <summary>
        /// 
        /// </summary>
        CenterLeft,
        /// <summary>
        /// 
        /// </summary>
        CenterRight,
        /// <summary>
        /// 
        /// </summary>
        Bottom,
        /// <summary>
        /// 
        /// </summary>
        BottomLeft,
        /// <summary>
        /// 
        /// </summary>
        BottomCenter,
        /// <summary>
        /// 
        /// </summary>
        BottomRight
    }
    /// <summary>
    /// 
    /// </summary>
    public static class Notify
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="player"></param>
        /// <param name="type"></param>
        /// <param name="pos"></param>
        /// <param name="msg"></param>
        /// <param name="time"></param>
        public static void Send(Player player, NotifyType type, NotifyPosition pos, string msg, int time)
        {
            string typeMsg = "";

            switch (type)
            {
                case NotifyType.Success:
                    typeMsg = "success";
                    Trigger.ClientEvent(player, "sounds.play2DRadio", "https://cdn.majestic-files.com/sounds/notification_success.ogg", 0.3f);
                    break;
                case NotifyType.Error:
                    typeMsg = "error";
                    Trigger.ClientEvent(player, "sounds.play2DRadio", "https://cdn.majestic-files.com/sounds/notification_error.ogg", 0.3f);
                    break;
                case NotifyType.Warning:
                    typeMsg = "warning";
                    Trigger.ClientEvent(player, "sounds.play2DRadio", "https://cdn.majestic-files.com/sounds/notification_warn.ogg", 0.3f);
                    break;
                case NotifyType.Alert:
                    typeMsg = "warning";
                    Trigger.ClientEvent(player, "sounds.play2DRadio", "https://cdn.majestic-files.com/sounds/notification_warn.ogg", 0.3f);
                    break;
                case NotifyType.Info:
                    typeMsg = "warning";
                    Trigger.ClientEvent(player, "sounds.play2DRadio", "https://cdn.majestic-files.com/sounds/notification_warn.ogg", 0.3f);
                    break;
                default:
                    return;
            }
            Trigger.ClientEvent(player, "client::addNotify", typeMsg, msg, time);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="player"></param>
        /// <param name="type"></param>
        /// <param name="pos"></param>
        /// <param name="msg"></param>
        /// <param name="time"></param>
        /// <param name="keyCode"></param>
        public static void SendToKey(Player player, NotifyType type, NotifyPosition pos, string msg, int time, int keyCode)
        {
            Trigger.ClientEvent(player, "notifyToKey", type, pos, msg, time, keyCode);
        }
    }
}
