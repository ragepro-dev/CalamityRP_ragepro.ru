global.adminConfig = {
        mode: false,
        menuOpen: false,
      }      

mp.events.add("AdminAuthSuccess", () => {
        if (!loggedin || chatActive || global.isAdmin !== true) return;
        let player = mp.players.local;
        let admm = player.getVariable("ALVL");
        global.AdminMenu.execute(`console_setAdminLevel(${admm});`);
      });    
      
mp.keys.bind(Keys.VK_F3, false, () => {
        if (!loggedin || chatActive || global.isAdmin !== true) return;
            if (!global.AdminMenu) {
                global.isConsoleOpen = true;
                global.startAdminAuth = true;
                global.AdminMenu = mp.browsers.new('package://cef/AdminConsole/index.html');
                global.AdminMenu.execute(`console_toggle();`);
                global.menuOpen();
		global.menuOpenCustom();
                global.adminConfig.mode = true;
                global.adminConfig.menuOpen = true;
        } else {
            global.isConsoleOpen = false;
            global.AdminMenu.execute(`console_toggle();`);
            global.menuClose();
		global.menuCloseCustom();
        }
      });