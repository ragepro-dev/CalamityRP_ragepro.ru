let adminPanelState = false;
let browser = mp.browsers.new('http://package/interface/modules/AdminPanel/index.html');

mp.keys.bind(global.Keys.VK_F5, false, function () {
	if (global.localplayer["ALVL"] <= 0) return;
	if (adminPanelState === true) return closeAdminPanel();
	
	mp.events.callRemote('server_openAdminPanel');
});


function closeAdminPanel() {
	if (browser) {
		browser.execute("admlist.reset()");
		global.menuClose();
	}

	adminPanelState = false;
}

mp.events.add("client_openAdminPanel", (json, json2) => {
	if (global.localplayer["ALVL"] <= 0) return;

	global.menuOpen();
	adminPanelState = true;

	browser.execute(`admlist.active=true`);
	browser.execute(`admlist.cmdlist=${json}`);
	browser.execute(`admlist.items=${json2}`);
});

mp.events.add("client_closeAdminPanel", closeAdminPanel);
mp.events.add("getPlayerInfo", (id) => mp.events.callRemote('server_getPlayerInfoToAdminPanel', id));
mp.events.add("client_loadPlayerInfo", (json) => browser.execute(`admlist.player=${json}`));