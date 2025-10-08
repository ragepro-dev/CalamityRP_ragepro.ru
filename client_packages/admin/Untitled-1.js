mp.events.add("AdminAuthSuccess", () => {
  if (!loggedin || chatActive || global.isAdmin !== true) return;
  let player = mp.players.local;
  let admm = player.getVariable("ALVL");
  global.AdminMenu.execute(`console_setAdminLevel(${admm});`);
});    

mp.keys.bind(Keys.VK_F8, false, () => {
  let player = mp.players.local;
  let admm = player.getVariable("ALVL");
  if (!loggedin || chatActive) return;
      if (!global.AdminMenu) {
          global.isConsoleOpen = true;
          global.startAdminAuth = true;
          global.AdminMenu = mp.browsers.new('package://cef/AdminMenu/index.html');
          global.AdminMenu.execute(`console_toggle();`);
          global.AdminMenu.execute(`console_setAdminLevel(${admm});`);
          global.menuOpen();
		global.menuOpenCustom();
  } else {
      global.isConsoleOpen = false;
      global.menuClose();
		global.menuCloseCustom();
      global.AdminMenu.execute(`console_toggle();`);
  }
});