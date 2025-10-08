let JailFormBrowser;

mp.events.add("client.jail.form", () => {
    JailFormBrowser = mp.browsers.new("package://cef/JailForm/index.html");
    global.menuOpen();
    global.menuOpenCustom();
});

mp.events.add("client.jail.server", (localId, article, time) => {
    mp.events.callRemote("server_prison_form", localId, article, time);
});

mp.events.add("client.jail.form.close.menu", () => {
    mp.events.callRemote("server.jail.form.close.menu");
})

mp.events.add("client.jail.form.close", () => {
    global.menuClose();
		global.menuCloseCustom();
    JailFormBrowser.destroy();
});
 
mp.events.add("client.jail.open.gate", () => {
    mp.game.object.doorControl(mp.game.joaat('dge_gate_prison_01'), 1818.252, 2608.384, 46.0, false, 0.0, 50.0, 0);
    mp.game.object.doorControl(mp.game.joaat('prop_gate_prison_01'), 1818.252, 2608.384, 46.0, false, 0.0, 50.0, 0);
});

mp.events.add("client.jail.close.gate", () => {
    mp.game.object.doorControl(mp.game.joaat('dge_gate_prison_01'), 1818.252, 2608.384, 46.0, true, 0.0, 50.0, 0);
    mp.game.object.doorControl(mp.game.joaat('prop_gate_prison_01'), 1818.252, 2608.384, 46.0, true, 0.0, 50.0, 0);
});