let AuthBrowser;

gm.events.add('client:AuthOpen', () => {
	if (!global.BanMenuActive)
	{
    		AuthBrowser = mp.browsers.new("package://cef/ucp/Auth/index.html");
    		AuthBrowser.execute(`app.Open()`);
    		global.menuOpen();
	}
});

gm.events.add('client:AuthClose', () => {
    AuthBrowser.execute(`app.Close()`);
    global.menuClose();
    AuthBrowser.destroy();
});
