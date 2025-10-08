const AleBrowser = mp.browsers.new("package://cef/MajesticCoins/index.html");

mp.events.add("everyday.coins.start", (coins, time, received) => {
    AleBrowser.execute(`app.Open()`);

    AleBrowser.execute(`app.coins='${coins}'`);
    AleBrowser.execute(`app.time='${time}'`);
    AleBrowser.execute(`app.received=${received}`); 
});

mp.events.add("client::everyday.coins.update", (time) => {
    AleBrowser.execute(`app.time='${time}'`);
});

mp.events.add("everyday.coins.stop", (time, received) => {

    AleBrowser.execute(`app.time='${time}'`);
    AleBrowser.execute(`app.received=${received}`); 
});

gm.events.add('client:close::Coins', () => {
    AleBrowser.execute(`app.Close()`);
});

gm.events.add('client:show::Coins', () => {
    AleBrowser.execute(`app.Open()`);
});