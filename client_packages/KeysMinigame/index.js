mp.events.add("keysMinigame.start", () => {
    const browser = mp.browsers.new(`package://cef/KeysMinigameCef/index.html`);
    browser.execute(`app.init()`);

    global.menuOpen();
		global.menuOpenCustom();
});

mp.events.add("keysMinigame.end", () => {

    global.menuClose();
		global.menuCloseCustom();
    mp.events.callRemote("KachalkaProcessEnd");
});