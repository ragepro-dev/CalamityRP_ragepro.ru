let Banned;
global.BanMenuActive = false;

mp.events.add("client::Banned", (login, staticId, admin, start, end, reason) => {
      Banned = mp.browsers.new("package://cef/Banned/index.html");

      global.menuOpen();
      global.BanMenuActive = true;

      Banned.execute(`app.login='${login}'`);
      Banned.execute(`app.static=${staticId}`);
      Banned.execute(`app.admin='${admin}'`);
      Banned.execute(`app.start='${start}'`);
      Banned.execute(`app.end='${end}'`);
      Banned.execute(`app.reason='${reason}'`);
});