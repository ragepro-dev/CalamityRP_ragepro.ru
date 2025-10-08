let RestoreBrowser;

gm.events.add('client:RestoreOpen', () => {
    RestoreBrowser = mp.browsers.new("package://cef/ucp/SendCode/index.html");
    RestoreBrowser.execute(`app.Open()`);
    global.menuOpen();
});

gm.events.add('client:RestoreClose', () => {
    RestoreBrowser.execute(`app.Close()`);
    global.menuClose();
    RestoreBrowser.destroy();
});
