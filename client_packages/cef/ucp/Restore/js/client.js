let CodeConfirmBrowser;

gm.events.add('client:CodeConfirmOpen', () => {
    CodeConfirmBrowser = mp.browsers.new("package://cef/ucp/Restore/index.html");
    CodeConfirmBrowser.execute(`app.Open()`);
    global.menuOpen();
});

gm.events.add('client:CodeConfirmClose', () => {
    CodeConfirmBrowser.execute(`app.Close()`);
    global.menuClose();
    CodeConfirmBrowser.destroy();
});
