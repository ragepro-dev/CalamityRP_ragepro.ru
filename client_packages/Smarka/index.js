mp.events.add("chideOn", () => {
    let player = mp.players.local;
	if (!player || !mp.players.exists(player)) return;
	player.disableOutgoingSync = true;
	player.alpha = 0;
});

mp.events.add("chideOff", () => {
    let player = mp.players.local;
	if (!player || !mp.players.exists(player)) return;
	player.disableOutgoingSync = false;
	player.alpha = 255;
});