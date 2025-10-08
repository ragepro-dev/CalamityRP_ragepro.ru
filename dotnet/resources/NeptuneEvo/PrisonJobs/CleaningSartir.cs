/*using System;
using System.Collections.Generic;
using GTANetworkAPI;
using NeptuneEvo.Character;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles
using NeptuneEvo.Core;
using Calamity.SDK;
using NeptuneEvo.Players;

namespace NeptuneEvo.Fractions
{

    class CleaningSartir : Script //скибиди туалет
    {

        private static nLog Log = new nLog("CleaningSartir");


        [ServerEvent(Event.ResourceStart)]
        public void Event_Cleaning_SartirsStart()
        {
            try
            {
                CustomColShape.CreateCylinderColShape(new Vector3(1764.5981, 2584.0708, 45.798435), 1, 2, 0, ColShapeEnums.ClearPoint, 12); 
                NAPI.Marker.CreateMarker(1, new Vector3(1764.5981, 2584.0708, 45.798435) - new Vector3(0, 0, 1.25), new Vector3(), new Vector3(), 1f, new Color(255, 255, 255, 220)); 

                CustomColShape.CreateCylinderColShape(new Vector3(1764.6022, 2582.224, 45.798435), 1, 2, 0, ColShapeEnums.ClearPoint, 12); 
                NAPI.Marker.CreateMarker(1, new Vector3(1764.6022, 2582.224, 45.798435) - new Vector3(0, 0, 1.25), new Vector3(), new Vector3(), 1f, new Color(255, 255, 255, 220)); 

                CustomColShape.CreateCylinderColShape(new Vector3(1764.5742, 2580.4995, 45.798435), 1, 2, 0, ColShapeEnums.ClearPoint, 12); 
                NAPI.Marker.CreateMarker(1, new Vector3(1764.5742, 2580.4995, 45.798435) - new Vector3(0, 0, 1.25), new Vector3(), new Vector3(), 1f, new Color(255, 255, 255, 220)); 

                CustomColShape.CreateCylinderColShape(new Vector3(1762.3691, 2583.6387, 45.798435), 1, 2, 0, ColShapeEnums.ClearPoint, 12); 
                NAPI.Marker.CreateMarker(1, new Vector3(1762.3691, 2583.6387, 45.798435) - new Vector3(0, 0, 1.25), new Vector3(), new Vector3(), 1f, new Color(255, 255, 255, 220)); 

                CustomColShape.CreateCylinderColShape(new Vector3(1762.2719, 2582.0571, 45.798435), 1, 2, 0, ColShapeEnums.ClearPoint, 12); 
                NAPI.Marker.CreateMarker(1, new Vector3(1762.2719, 2582.0571, 45.798435) - new Vector3(0, 0, 1.25), new Vector3(), new Vector3(), 1f, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(new Vector3(1762.3926, 2580.253, 45.798435), 1, 2, 0, ColShapeEnums.ClearPoint, 12);
                NAPI.Marker.CreateMarker(1, new Vector3(1762.3926, 2580.253, 45.798435) - new Vector3(0, 0, 1.25), new Vector3(), new Vector3(), 1f, new Color(255, 255, 255, 220));
                Log.Write("Loaded", nLog.Type.Success);
            }
            catch (Exception e)
            {
                Log.Write(e.ToString(), nLog.Type.Error);
            }
        }

        [Interaction(ColShapeEnums.ClearPoint)]
        private static void OpenClearPoint(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;
            if (sessionData.TimersData.ArrestTimer != null)
            {
                Main.OnAntiAnim(player);
                BasicSync.AttachObjectToPlayer(player, NAPI.Util.GetHashKey("prop_cs_mop_s"), 57005, new Vector3(0.15, 0.04, 0), new Vector3(130, 70, 0));
                player.PlayAnimation("anim@amb@drug_field_workers@rake@male_b@base", "base", 39);
                NAPI.Task.Run(() => {
                    try
                    {
                        if (player != null)
                        {
                            player.StopAnimation();
                            Main.OffAntiAnim(player);
                            MoneySystem.Wallet.Change(player, 1000);
                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы успешно помыли полы!", 3000);
                        }
                    }
                    catch { }
                }, 4000);
            } else
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не отсиживаете срок в тюрьме", 3000);
            }
        }
        

    }
}*/
