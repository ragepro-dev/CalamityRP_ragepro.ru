mp.keys.bind(Keys.VK_END, false, function(){
    global.__callRemote_Event_EL("keyend");
});

mp.keys.bind(Keys.VK_DELETE, false, function(){
    global.__callRemote_Event_EL("keydelete");
});

let cooldown = 30000;
let lastTrigger = 0;

mp.events.add(global.renderName["__250ms"], () => {
    const getGroundZ = mp.game.gameplay.getGroundZFor3dCoord(mp.players.local.position.x, mp.players.local.position.y, mp.players.local.position.z + 1, 0, false);

    if (mp.players.local.position.z < getGroundZ) {
        let currentTime = new Date().getTime();

        if (currentTime - lastTrigger >= cooldown) {
            global.__callRemote_Event_EL("iac:underground");
            lastTrigger = currentTime;
        }
    }
});

let cooldown23 = 40000;
let lastTrigger23 = 0;

mp.events.add(global.renderName["__500ms"], () => {
    const groundZ = mp.game.gameplay.getGroundZFor3dCoord(
        mp.players.local.position.x,
        mp.players.local.position.y,
        mp.players.local.position.z,
        0,
        false
    );
    
    if (mp.players.local.position.z - groundZ > 5 && mp.players.local.isJumping()) {
        let currentTime23 = new Date().getTime();
   
     	if (currentTime23 - lastTrigger23 >= cooldown23) {
        	global.__callRemote_Event_EL("iac:highjump");
        	lastTrigger23 = currentTime23;
     	}
     }
});


let cooldown2 = 26000;
let lastTrigger2 = 0;
let lastShotTime = 0;
let maxInverval = 50;

mp.events.add('playerWeaponShot', () => {
    let currentTime2 = new Date().getTime();

    if (currentTime2 - lastShotTime < maxInverval) {
        if (currentTime2 - lastTrigger2 >= cooldown2) {
            global.__callRemote_Event_EL("iac:fastshot");
            lastTrigger2 = currentTime2;
        }
    }
    lastShotTime = currentTime2;
});

let cooldownAC05 = 20000;
let lastTriggerAC05 = 0;

mp.events.add('playerWeaponDamage', (victim, killer, weaponHash, damage) => {
    let maxDamage = 200;
    
    if (damage > maxDamage) {
        let currentTimeAC05 = new Date().getTime();

        if (currentTimeAC05 - lastTriggerAC05 >= cooldownAC05) {
            global.__callRemote_Event_EL("iac:superdamage");
            lastTriggerAC05 = currentTimeAC05;
        }
    }
});
