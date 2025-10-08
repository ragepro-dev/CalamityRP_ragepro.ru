let RegBrowser;

gm.events.add('client:RegOpen', () => {
    RegBrowser = mp.browsers.new("package://cef/ucp/Reg/index.html");
    RegBrowser.execute(`app.Open()`);
    global.menuOpen();
});

gm.events.add('client:RegClose', () => {
    RegBrowser.execute(`app.Close()`);
    global.menuClose();
    RegBrowser.destroy();
});
