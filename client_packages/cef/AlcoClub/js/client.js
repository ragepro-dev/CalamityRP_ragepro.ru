let ClubMenu;

mp.events.add("client::openClubMenu", () => {
    ClubMenu = mp.browsers.new("package://cef/AlcoClub/index.html");
    global.menuOpen();
    global.menuOpenCustom();
});

mp.events.add("client::closeClubMenu", () => {
    global.menuClose();
    global.menuCloseCustom();
    ClubMenu.destroy();
});

mp.events.add("client::buyTequila", () => {
   mp.events.callRemote('server::menu_alco', 0, 0);
});

mp.events.add("client::buyWhiskey", () => {
   mp.events.callRemote('server::menu_alco', 0, 1);
});

mp.events.add("client::buyVodka", () => {
   mp.events.callRemote('server::menu_alco', 0, 2);
});

mp.keys.bind(Keys.VK_ESC, false, () => {
        if (!loggedin) return;
            if (global.ClubMenu) {
                global.menuClose();
    		global.menuCloseCustom();
    		ClubMenu.destroy();
             }
      });