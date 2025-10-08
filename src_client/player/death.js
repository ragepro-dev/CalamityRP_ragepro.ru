global.deathTimerOn = false;
let deathTimer = 0;


// Disable auto screen fade
mp.game.gameplay.disableAutomaticRespawn(true);
mp.game.gameplay.ignoreNextRestart(true);
mp.game.gameplay.setFadeOutAfterDeath(false);
mp.game.gameplay.setFadeInAfterDeathArrest(false);
mp.game.gameplay.setFadeInAfterLoad(false);

gm.events.add('DeathTimer', (time) => {
	try
	{
		if (typeof time === 'number' && Math.round(time) >= 1) {
			global.deathTimerOn = true;
			//global.localplayer.setInvincible(true);
			deathTimer = new Date().getTime() + Math.round(time);			
		} else if (global.deathTimerOn) {
			mp.events.call("clearCarryng");
			global.deathTimerOn = false;
			//global.localplayer.setInvincible(false);
			global.binderFunctions.c_globalEscape (true);
			mp.events.call("client.phone.close");
			//mp.events.call('hud.tip', "location", "ems");
		}
	}
	catch (e) 
	{
		mp.events.callRemote("client_trycatch", "player/death", "DeathTimer", e.toString());
	}
});

var blockcontrols = false;
var fullblockcontrols = false;

gm.events.add('blockMove', function (argument) {
	try
	{
		blockcontrols = argument;
	}
	catch (e) 
	{
		mp.events.callRemote("client_trycatch", "player/death", "blockMove", e.toString());
	}
});

gm.events.add('fullblockMove', function (argument) {
	try
	{
		fullblockcontrols = argument;
	}
	catch (e) 
	{
		mp.events.callRemote("client_trycatch", "player/death", "fullblockMove", e.toString());
	}
});

gm.events.add("playerDeath", async (player, reason, killer) =>  {
	try
	{
        if (!global.loggedin) return;
        else if (player !== global.localplayer) return;
		global.binderFunctions.c_globalEscape (true);
		mp.events.call("client.phone.close");
		if (global.localplayer.vehicle) {
			global.localplayer.clearTasks();
			global.localplayer.clearTasksImmediately();
		}
		if (!global.inAirsoftLobby || global.inAirsoftLobby == -1) {
			mp.game.audio.playSoundFrontend(-1, "MP_Flash", "WastedSounds", true);
			mp.game.graphics.startScreenEffect("DeathFailMPIn", 0, true);
			mp.game.cam.setCamEffect(1);
			mp.game.gameplay.disableAutomaticRespawn(true);
			mp.game.gameplay.ignoreNextRestart(true);
			mp.game.gameplay.setFadeOutAfterDeath(false);
			mp.game.gameplay.setFadeInAfterDeathArrest(false);
			mp.game.gameplay.setFadeInAfterLoad(false);
		}
	}
	catch (e) 
	{
		mp.events.callRemote("client_trycatch", "player/death", "playerDeath", e.toString());
	}
});

gm.events.add("playerSpawn", () => {
	try
	{
        if (!global.loggedin) return;
		global.deathTimerOn = false;
		//mp.players.local.setToRagdoll(1, 1, 0, false, false, false);
		mp.game.graphics.stopScreenEffect("DeathFailMPIn");
		global.lastCheck = new Date().getTime();
		global.closeDialog();
		if (global.isDeath)
		{
			mp.events.callRemote("client:dobiv");
		}
	}
	catch (e) 
	{
		mp.events.callRemote("client_trycatch", "player/death", "playerSpawn", e.toString());
	}
});

mp.keys.bind(Keys.VK_R, false, () => {
	if (global.isDeath !== true || global.isAdmin !== true) return;
	
	mp.events.callRemote("ReviveFuncEvent");
	mp.events.call('notify', 3, 0, "Вы реанимировали себя.", 3000);
});

gm.events.add("render", () => {
	if (!global.loggedin) return;
	if (global.isDeath)
	{
	}
	else if (blockcontrols || fullblockcontrols)
	{
	}
	if (global.deathTimerOn)
	{
		const secondsLeft = Math.trunc((deathTimer - new Date().getTime()) / 1000);
		if (secondsLeft >= 0)
		{
			gm.discord(translateText("Без сознания"));

			const minutes = Math.trunc(secondsLeft / 60);
			const seconds = secondsLeft % 60;

			mp.game.graphics.drawText(translateText("До смерти: {0}:{1}", global.formatIntZero(minutes, 2), global.formatIntZero(seconds, 2)), [0.5, 0.8], {
				font: 0,
				color: [255, 255, 255, 200],
				scale: [0.35, 0.35],
				outline: true
			});
		}
	}
});