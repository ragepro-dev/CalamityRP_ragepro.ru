let TeoriaMenu;

mp.events.add("client:teoria_autoschool:open", () => {
    TeoriaMenu = mp.browsers.new("package://cef/DrivingSchool/index.html");
    TeoriaMenu.execute(`AutoSchool.Open()`);
    global.menuOpen();
    global.menuOpenCustom();
});

mp.events.add("client::teoria_autoschool:buytest", () => {
    TeoriaMenu.execute(`AutoSchool.page=1`);
});

mp.events.add("client:teoria_autoschool:close", () => {
    global.menuClose();
    global.menuCloseCustom();
    TeoriaMenu.execute(`AutoSchool.Close()`);
    TeoriaMenu.execute(`AutoSchool.page=0`);
    TeoriaMenu.execute(`AutoSchool.timer=null`);
    TeoriaMenu.destroy();
});