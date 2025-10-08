using Discord;
using Discord.Commands;
using Discord.WebSocket;
using GTANetworkAPI;
using Calamity.SDK;
using MySqlConnector;
using NeptuneEvo.Core;
using NeptuneEvo.Players.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Color = Discord.Color;

namespace NeptuneEvo.AleSystems
{
    class Bot
    {
        private static DiscordSocketClient client;
        private static readonly nLog Log = new nLog("Discord");
        private static string Token = "yDCYDxLNEVgY6bjFZU23lLb3MMM5JlcG";
        private static ulong DiscordServer = 1257184069196709949;

        public static List<string> allAdmins1 = new List<string>();

        public static void Main()
        {
            //new Bot().MainAsync().GetAwaiter().GetResult();
        }
        private async Task MainAsync()
        {
            //client = new DiscordSocketClient();
            //client.MessageReceived += CommandsHandler;
            //client.Log += Log1;


            //await client.LoginAsync(TokenType.Bot, Token);
            //await client.StartAsync();
            //await client.SetGameAsync("Calamity-rp.fun");
            //await client.SetStatusAsync(UserStatus.DoNotDisturb);
        }
        private Task Log1(LogMessage arg)
        {
            Log.Write($"{arg.ToString()}", nLog.Type.Info);
            return Task.CompletedTask;
        }

        public static void PlayerDisconn(Player player)
        {
            //try
            //{
            //    if (!NeptuneEvo.Main.Playerss.ContainsKey(player)) return;
            //    if (player == null) return;
            //    var acc = NeptuneEvo.Main.Playerss[player];
            //    if (acc.AdminLVL > 0)
            //    {
            //        if (player == null) return;
            //        int lastlastlast = 1;
            //        string time = $"{lastlastlast / 60}:{lastlastlast % 60}";
            //        int allAdmins = 0;
            //        foreach (Player admin in NAPI.Pools.GetAllPlayers())
            //        {
            //            if (!NeptuneEvo.Main.Playerss.ContainsKey(admin)) continue;
            //            if (NeptuneEvo.Main.Playerss[admin].AdminLVL <= 0) continue;
            //            allAdmins++;

            //        }
            //        foreach (var p in NeptuneEvo.Main.Playerss)
            //        {
            //            if (p.Value.AdminLVL < 1) continue;
            //            string[] split = p.Key.Name.Split("_");
            //            if (acc.LastName == "")
            //            {
            //                allAdmins1.Remove($"{p.Key.Name}");
            //                var embed = new EmbedBuilder()
            //                    .WithTitle($"{acc.FirstName} #{acc.UUID} [{acc.AdminLVL}] вышел из игры.")
            //                    .AddField("Администраторы на сервере:", $"- {NeptuneEvo.Main.Playerss[p.Key].FirstName} {NeptuneEvo.Main.Playerss[p.Key].LastName} #{NeptuneEvo.Main.Playerss[p.Key].UUID} [{NeptuneEvo.Main.Playerss[p.Key].AdminLVL}]", true)
            //                    .WithColor(new Color(255, 0, 0))
            //                    .Build();
            //                client.GetGuild(DiscordServer).GetTextChannel(1251851461525246003).SendMessageAsync(embed: embed);
            //            }
            //            else
            //            {
            //                allAdmins1.Remove($"{p.Key.Name}");
            //                var embed = new EmbedBuilder()
            //                    .WithTitle($"{acc.FirstName} {acc.LastName} #{acc.UUID} [{acc.AdminLVL}] вышел из игры.")
            //                    .AddField("Администраторы на сервере:", $"- {NeptuneEvo.Main.Playerss[p.Key].FirstName} {NeptuneEvo.Main.Playerss[p.Key].LastName} #{NeptuneEvo.Main.Playerss[p.Key].UUID} [{NeptuneEvo.Main.Playerss[p.Key].AdminLVL}]", true)
            //                    .WithColor(new Color(255, 0, 0))
            //                    .Build();
            //                client.GetGuild(DiscordServer).GetTextChannel(1251851461525246003).SendMessageAsync(embed: embed);
            //            }
            //        }
            //    }
            //}
            //catch { }
        }
        public static void PlayerConn(Player player)
        {
            //try
            //{
            //    if (!NeptuneEvo.Main.Playerss.ContainsKey(player)) return;
            //    if (player == null) return;
            //    var acc = NeptuneEvo.Main.Playerss[player];
            //    if (acc.AdminLVL > 0)
            //    {
            //        if (player == null) return;
            //        int lastlastlast = 1;
            //        string time = $"{lastlastlast / 60}:{lastlastlast % 60}";
            //        int allAdmins = 0;
            //        foreach (Player admin in NAPI.Pools.GetAllPlayers())
            //        {
            //            if (!NeptuneEvo.Main.Playerss.ContainsKey(admin)) continue;
            //            if (NeptuneEvo.Main.Playerss[admin].AdminLVL <= 0) continue;
            //            allAdmins++;

            //        }
            //        foreach (var p in NeptuneEvo.Main.Playerss)
            //        {
            //            if (p.Value.AdminLVL < 1) continue;
            //            string[] split = p.Key.Name.Split("_");
            //            if (acc.LastName == "")
            //            {
            //                allAdmins1.Add($"{p.Key.Name}");
            //                var embed = new EmbedBuilder()
            //                    .WithTitle($"{acc.FirstName} #{acc.UUID} [{acc.AdminLVL}] заходит в игру.")
            //                    .AddField("Администраторы на сервере:", $"{allAdmins1}", true)
            //                    .WithColor(new Color(91, 255, 108))
            //                    .Build();
            //                client.GetGuild(DiscordServer).GetTextChannel(1251851461525246003).SendMessageAsync(embed: embed);
            //            }
            //            else
            //            {
            //                allAdmins1.Add($"{p.Key.Name}");
            //                var embed = new EmbedBuilder()
            //                    .WithTitle($"{acc.FirstName} {acc.LastName} #{acc.UUID} [{acc.AdminLVL}] заходит в игру.")
            //                    .AddField("Администраторы на сервере:", $"{allAdmins1}", true)
            //                    .WithColor(new Color(91, 255, 108))
            //                    .Build();
            //                client.GetGuild(DiscordServer).GetTextChannel(1251851461525246003).SendMessageAsync(embed: embed);
            //            }
            //        }
            //    }
            //}
            //catch { }
        }
        public static void SendSpamMsg(string type)
        {
            //switch (type)
            //{
            //    case "DISCORD":
            //        NAPI.Chat.SendChatMessageToAll("[Информация] Уважаемые игроки! Вступайте в наш дискорд проекта - 1. Не пропускайте важные новости из жизни сервера мимо себя!");
            //        client.GetGuild(DiscordServer).GetTextChannel(1251589569988657232).SendMessageAsync($"[АВТОРЕКЛАМА] Бот прорекламировал дискорд.");
            //        return;
            //    case "DONATE":
            //        NAPI.Chat.SendChatMessageToAll("[Информация] Уважаемые игроки! Наш проект имеет официальный сайт - 1! На нём вы можете связаться с тех. поддержкой сервера, посмотреть список обновлений и конечно поддержать материально проект.");
            //        client.GetGuild(DiscordServer).GetTextChannel(1251589569988657232).SendMessageAsync($"[АВТОРЕКЛАМА] Бот напомнил о сайте и донатах.");
            //        return;
            //    case "VK":
            //        NAPI.Chat.SendChatMessageToAll("[Информация] Уважаемые игроки! Вступайте в наше сообщество Вконтакте - 1. Не пропускайте важные новости из жизни сервера мимо себя!");
            //        client.GetGuild(DiscordServer).GetTextChannel(1251589569988657232).SendMessageAsync($"[АВТОРЕКЛАМА] Бот напомнил о группе вк.");
            //        return;
            //}
        }
        public static void SendLog(params object[] args)
        {
            //try
            //{

            //    NAPI.Task.Run(async () =>
            //    {
            //        switch (args[0])
            //        {
            //            case "ADMIN":
            //                //if (args.Length < 3) return;
            //                var embed = new EmbedBuilder()
            //                    .WithTitle($"Админское действие")
            //                    .AddField("Дата: ", $"{DateTime.Now.ToString("dd.MM.yyyy")}", true)
            //                    .AddField("Время: ", $"{DateTime.Now.ToString("HH:mm:ss")}", true)
            //                    .AddField("Админ: ", $"{Convert.ToString(args[1]).Replace("_", " ")}", true)
            //                    .AddField("Действие: ", $"{args[2]}", true)
            //                    .AddField("Игрок: ", $"{Convert.ToString(args[3]).Replace("_", " ")}", true)
            //                    .WithColor(new Color(255, 0, 0))
            //                    .Build();
            //                await client.GetGuild(DiscordServer).GetTextChannel(1251845561318117418).SendMessageAsync(embed: embed);
            //                return;
            //            case "ADMIN_V2":
            //                embed = new EmbedBuilder()
            //                    .WithTitle($"Админское действие v2")
            //                    .AddField("Дата: ", $"{DateTime.Now.ToString("dd.MM.yyyy")}", true)
            //                    .AddField("Время: ", $"{DateTime.Now.ToString("HH:mm:ss")}", true)
            //                    .AddField("Действие: ", $"{args[1]}", true)
            //                    .WithColor(new Color(255, 0, 0))
            //                    .Build();
            //                await client.GetGuild(DiscordServer).GetTextChannel(1258908971062792263).SendMessageAsync(embed: embed);
            //                return;
            //            case "ANTICHEAT":
            //                embed = new EmbedBuilder()
            //                    .WithTitle($"Античит")
            //                    .AddField("Дата: ", $"{DateTime.Now.ToString("dd.MM.yyyy")}", true)
            //                    .AddField("Время: ", $"{DateTime.Now.ToString("HH:mm:ss")}", true)
            //                    .AddField("Триггер: ", $"{args[1]}", true)
            //                    .WithColor(new Color(255, 0, 0))
            //                    .Build();
            //                await client.GetGuild(DiscordServer).GetTextChannel(1258926799388147866).SendMessageAsync(embed: embed);
            //                return;
            //            case "ERROR":
            //                embed = new EmbedBuilder()
            //                    .WithTitle($"Ошибка!")
            //                    .AddField("Дата: ", $"{DateTime.Now.ToString("dd.MM.yyyy")}", true)
            //                    .AddField("Время: ", $"{DateTime.Now.ToString("HH:mm:ss")}", true)
            //                    .AddField("Ошибка: ", $"{args[1]}", true)
            //                    .WithColor(new Color(255, 0, 0))
            //                    .Build();
            //                await client.GetGuild(DiscordServer).GetTextChannel(1258909696002228276).SendMessageAsync(embed: embed);
            //                return;
            //            case "CHAT":
            //                embed = new EmbedBuilder()
            //                    .WithTitle($"Чат")
            //                    .AddField("Дата: ", $"dd.MM.yyyy", true)
            //                    .AddField("Время: ", $"{DateTime.Now.ToString("HH:mm")}", true)
            //                    .AddField("Сообщение: ", $"{args[1]}", true)
            //                    .WithColor(new Color(255, 255, 155))
            //                    .Build();
            //                await client.GetGuild(DiscordServer).GetTextChannel(1251852814603518082).SendMessageAsync(embed: embed);
            //                return;
            //            case "STOCK":
            //                //if (args.Length < 5) return;
            //                embed = new EmbedBuilder()
            //                    .WithTitle($"Крафтинг")
            //                    .AddField("Дата: ", $"dd.MM.yyyy", true)
            //                    .AddField("Время: ", $"{DateTime.Now.ToString("HH:mm")}", true)
            //                    .AddField("Фракция: ", $"{args[1]}", true)
            //                    .AddField("UUID: ", $"{args[2]}", true)
            //                    .AddField("Тип:", $"{args[3]}", true)
            //                    .AddField("Количество:", $"{args[4]}", true)
            //                    .AddField("В склад?:", $"{args[5]}", true)
            //                    .WithColor(new Color(255, 255, 255))
            //                    .Build();
            //                await client.GetGuild(DiscordServer).GetTextChannel(1251845685033308190).SendMessageAsync(embed: embed);
            //                return;
            //            case "MONEY":
            //                //if (args.Length < 4) return;
            //                embed = new EmbedBuilder()
            //                    .WithTitle($"Деньги")
            //                    .AddField("Дата: ", $"dd.MM.yyyy", true)
            //                    .AddField("Время: ", $"{DateTime.Now.Hour}:{DateTime.Now.Minute}", true)
            //                    .AddField("Игрок 1: ", $"{Convert.ToString(args[1]).Replace("_", " ")}", true)
            //                    .AddField("Игрок 2: ", $"{Convert.ToString(args[2]).Replace("_", " ")}", true)
            //                    .AddField("Колличество:", $"{args[3]}", true)
            //                    .AddField("Действие:", $"{args[4]}", true)
            //                    .WithColor(new Color(155, 255, 111))
            //                    .Build();
            //                await client.GetGuild(DiscordServer).GetTextChannel(1251845890541490206).SendMessageAsync(embed: embed);
            //                return;
            //            case "BAN":
            //                //if (args.Length < 4) return;
            //                embed = new EmbedBuilder()
            //                    .WithTitle($"Бан")
            //                    .AddField("Дата: ", $"dd.MM.yyyy", true)
            //                    .AddField("Время: ", $"{DateTime.Now.Hour}:{DateTime.Now.Minute}", true)
            //                    .AddField("Игрок: ", $"{Convert.ToString(args[1]).Replace("_", " ")}", true)
            //                    .AddField("Разбан: ", $"{args[2]}", false)
            //                    .AddField("Причина:", $"{args[3]}", false)
            //                    .AddField("Хард?:", $"{args[4]}", false)
            //                    .WithColor(new Color(255, 81, 13))
            //                    .Build();
            //                await client.GetGuild(DiscordServer).GetTextChannel(1251845618389876778).SendMessageAsync(embed: embed);
            //                return;
            //            case "CONN":
            //                //if (args.Length < 6) return;
            //                embed = new EmbedBuilder()
            //                    .WithTitle($"Присоединение")
            //                    .AddField("Дата: ", $"dd.MM.yyyy", true)
            //                    .AddField("Время: ", $"{DateTime.Now.Hour}:{DateTime.Now.Minute}", true)
            //                    .AddField("Игрок: ", $"{Convert.ToString(args[1]).Replace("_", " ")}", true)
            //                    .AddField("UUID: ", $"{args[2]}", false)
            //                    .AddField("ID:", $"{args[5]}", true)
            //                    .AddField("SocialClub:", $"{args[3]}", false)
            //                    .AddField("HWID:", $"{args[4]}", false)
            //                    .AddField("IP:", $"{args[6]}", true)
            //                    .WithColor(new Color(67, 140, 239))
            //                    .Build();
            //                await client.GetGuild(DiscordServer).GetTextChannel(1251845737873018910).SendMessageAsync(embed: embed);
            //                return;
            //            case "EVENTS":
            //                //if (args.Length < 4) return;
            //                embed = new EmbedBuilder()
            //                    .WithTitle($"Ивент")
            //                    .AddField("Дата: ", $"dd.MM.yyyy", true)
            //                    .AddField("Время: ", $"{DateTime.Now.Hour}:{DateTime.Now.Minute}", true)
            //                    .AddField("Создатель: ", $"{Convert.ToString(args[1]).Replace("_", " ")}", true)
            //                    .AddField("Название: ", $"{args[2]}", false)
            //                    .AddField("Лимит участников:", $"{args[3]}", false)
            //                    .AddField("Старт:", $"{args[4]}", false)
            //                    .WithColor(new Color(79, 67, 239))
            //                    .Build();
            //                await client.GetGuild(DiscordServer).GetTextChannel(1251845491797266443).SendMessageAsync(embed: embed);
            //                return;
            //        }
            //    });

            //}
            //catch { }
        }
        public static void ChangeOnline(int onl)
        {
            /*NAPI.Task.Run(async () =>
              {
                  await client.GetGuild(DiscordServer).GetVoiceChannel(1001911853670207498).ModifyAsync(prop => prop.Name = $"онлайн сервера: {onl}");
              });*/
        }// Не разкоментировать!
        private Task CommandsHandler(SocketMessage arg)
        {
            if (!arg.Author.IsBot)
            {
                if (arg.Channel.Id != 1251860236101357640) return Task.CompletedTask;
                if (arg.Author.Id != 584683916607356948) return Task.CompletedTask;
                if (arg.Content.StartsWith("!global"))
                {
                    char[] MyChar = { '!', 'g', 'l', 'o', 'b', 'a', 'l', ' ' };
                    NAPI.Chat.SendChatMessageToAll("!{#f25c49}" + $"[GLOBAL]: {arg.Content.TrimStart(MyChar)}");
                    arg.Channel.SendMessageAsync($"{arg.Author.Mention} Пишем в глобальный чат...");
                    return Task.CompletedTask;
                }
                if (arg.Content.StartsWith("!stop"))
                {
                    if (arg.Author.Id != 584683916607356948)
                    {
                        arg.Channel.SendMessageAsync($"{arg.Author.Mention} Недостаточно прав.");
                        return Task.CompletedTask;
                    }
                    arg.Channel.SendMessageAsync($"Сервер был выключен по команде игрока {arg.Author.Mention}.");
                    return Task.CompletedTask;
                }
            }
            return Task.CompletedTask;
        }
    }
}
