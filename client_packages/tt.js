const mSP = 30;
let lastCheck = 0;
let prevP = new mp.Vector3(0, 0, 0);
let cooldown = 22000;
let lastTrigger = 0;

function distAnalyze() {
    const currentTime = new Date().getTime();
    
    if (currentTime - lastCheck < 100) return;
    lastCheck = currentTime;

    if (!mp.players.local || !mp.players.local.position) return;

    const temp = mp.players.local.position;
    const dist = mp.game.gameplay.getDistanceBetweenCoords(prevP.x, prevP.y, prevP.z, temp.x, temp.y, temp.z, true);
    
    prevP = temp;

    if (mp.players.local.isInAnyVehicle(true)) return;

    if (dist > mSP) {
        let currentTime = new Date().getTime();

        if (currentTime - lastTrigger >= cooldown) {
            mp.events.callRemote("N3wTe4tAcD3ttyft65");
            lastTrigger = currentTime;
        }
    }
}

mp.events.add('acpos', () => {
    acheat.pos();
    acheat.start();
});

const acheat = {
    pos: () => {
        prevP = mp.players.local.position;
    },
    start: () => {
        setInterval(distAnalyze, 2000);
    }
};
