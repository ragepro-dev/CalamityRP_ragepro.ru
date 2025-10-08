import CamerasManager from './modules/camerasManager';

import SCENARIO_CLUB from './data/club'; // autum
import SCENARIO_XMAS from './data/xmas'; // xmas
import SCENARIO_XMAS2 from './data/xmas2'; // xmas
import SCENARIO_STREETRACE from './data/streetRace'; // spring
import SCENARIO_BEACH from './data/beach'; // summer

export const currentScenario = getSeason();
export let mainCamera;

let timeout;

let pedsPool = [], 
    vehiclesPool = [],
    interiorId = 0;

function getSeason() {
    const date = new Date();
    const year = date.getFullYear();
    
    const isBetween = (start, end) => {
        const startDate = new Date(start);
        const endDate = new Date(end);
        return date >= startDate && date <= endDate;
    }

    const isDecember = isBetween(`${year}-12-01T00:00:00`, `${year}-12-31T23:59:59`);
    const isJanuary = isBetween(`${year}-01-01T00:00:00`, `${year}-01-15T00:00:00`);
    const isMarch = isBetween(`${year}-01-01T00:00:00`, `${year}-03-01T00:00:00`);
    const isSpring = isBetween(`${year}-03-01T00:00:00`, `${year}-05-31T23:59:59`);
    const isSummer = isBetween(`${year}-06-01T00:00:00`, `${year}-08-31T23:59:59`);

    if (isDecember || isJanuary) {
        return SCENARIO_XMAS2;
    } else if (isDecember || isMarch) {
        return SCENARIO_XMAS;
    } else if (isSpring) {
        return SCENARIO_STREETRACE;
    } else if (isSummer) {
        return SCENARIO_BEACH;
    } else {
        return SCENARIO_CLUB;
    }
}

async function startScenario() {
    mp.game.cam.doScreenFadeOut(0);
    mp.game.streaming.clearFocus();

    await global.wait(1500);

    global.localplayer.position = currentScenario.playerPosition;
    global.localplayer.freezePosition(true);

    mp.game.streaming.requestIpl(currentScenario.iplName);
    if (currentScenario.deleteObjects)
        currentScenario.deleteObjects.forEach(data => {
            mp.game.entity.createModelHide(data.x, data.y, data.z, data.radius, data.model, true);
        });

    if (currentScenario.disableStaticEmitters) {
        currentScenario.disableStaticEmitters.forEach(staticEmitter => {
            mp.game.audio.setStaticEmitterEnabled(staticEmitter, false);
        });
    }

    createPeds();
    createVehicles();

    mp.game.audio.startAudioScene('CHARACTER_CHANGE_IN_SKY_SCENE');

    for (let i = 0; i < 500; i++) {
        if (pedsPool.filter(x => x.isScenReady).length == currentScenario.peds.length
            && vehiclesPool.filter(x => x.isScenReady).length == currentScenario.vehicles.length) {
            break;
        }

        await global.wait(1);
    }

    currentScenario.isPlaying = true;
    interiorId = mp.game.interior.getInteriorAtCoords(currentScenario.playerPosition.x, currentScenario.playerPosition.y, currentScenario.playerPosition.z)

    while (!global.authorizationOpened) {
        await global.wait(1);
    }

    global.FadeScreen(false, 500);
    mp.game.cam.doScreenFadeIn(500);

    mp.gui.cursor.show(false, false);

    createCamera(0);
}

function stopScenario() {
    currentScenario.isPlaying = false;

    destroyCamera();
    destroyPeds();
    destroyVehicles();
	
    if (mp.game.streaming.isIplActive(currentScenario.iplName))
        mp.game.streaming.removeIpl(currentScenario.iplName);

    if (timeout != null)
        clearTimeout(timeout);

    timeout = null;
}

function createCamera(index) {
    let intro = currentScenario;
    if (!intro.isPlaying) return;

    var cameraSettings = intro.cameras[index];
    if (typeof(cameraSettings) == 'undefined') {
        createCamera(0);
        return;
    }

    let camType = typeof(cameraSettings.to) == 'undefined' ? "default" : "interpolate";
    destroyCamera();

    mainCamera = CamerasManager.createCamera("intro", "default", cameraSettings.from.pos, new mp.Vector3(0, 0, 0), cameraSettings.from.fov);
    CamerasManager.setDof(mainCamera, cameraSettings.from.dof);
    CamerasManager.pointAtCoord(mainCamera, cameraSettings.from.pointAt);

    CamerasManager.setActiveCamera(mainCamera, true);

    if (camType == "interpolate") {
        CamerasManager.setActiveCameraWithInterpPoint(mainCamera, cameraSettings.to.pos, cameraSettings.to.pointAt, cameraSettings.duration, 0, 0, 
            cameraSettings.to.fov, cameraSettings.to.dof);
    }

    timeout = setTimeout(() => {
        createCamera(index + 1);
    }, camType == "interpolate" ? cameraSettings.duration : intro.defaultSceneDuration);
}

function destroyCamera() {
    if (mainCamera != null) {
        mainCamera.destroy();
        mainCamera = null;
        mp.game.cam.renderScriptCams(false, true, 0, true, true);
    }
}

function createPeds() {
    currentScenario.peds.forEach(data => {
        const entity = mp.peds.new(mp.game.joaat(data.model), data.position, data.heading || data.rotation.z, global.localplayer.dimension);

        entity.scenData = data;
        entity.isScenReady = false;

        pedsPool.push(entity);
        onStream(entity);
    });
}

function destroyPeds() {
    pedsPool.forEach(entity => entity.destroy());
    pedsPool = [];
}

function createVehicles() {
    currentScenario.vehicles.forEach(data => {
        var veh = mp.vehicles.new(mp.game.joaat(data.model), data.position, {
            numberPlate: data.numberPlate,
            heading: data.rotation,
            dimension: global.localplayer.dimension,
        });

        veh.scenData = data;
        veh.isScenReady = false;

        if (typeof(data.freezePosition) === 'boolean')
            veh.freezePosition(data.freezePosition);
        
        vehiclesPool.push(veh);
        onStream(veh);
    });
}

function destroyVehicles() {
    vehiclesPool.forEach(entity => entity.destroy());
    vehiclesPool = [];
}

function onStream(entity) {
    if (!entity || entity.handle == 0 || !entity.scenData) 
        return;
    
    let data = entity.scenData;
    switch(entity.type) {
        case "ped":
            if (typeof(data.animation) !== 'undefined') {
                global.requestAnimDict(data.animation.animDict).then(async () => {
                    if (!entity || !entity.handle || !mp.peds.exists(entity)) return;
                    
                    while (!entity.isPlayingAnim(data.animation.animDict, data.animation.animName, 3)) {
                        entity.taskPlayAnim(data.animation.animDict, data.animation.animName, 8, 1.0, -1, 1, 0, false, false, false); 
                        await global.wait(1);
                    }
                });
            }

            if (typeof(data.scenario) !== 'undefined')
                entity.taskStartScenarioAtPosition(data.scenario, data.position.x, data.position.y, data.position.z, data.heading || data.rotation.z, -1, !1, !0);

            if (typeof(data.freezePosition) === 'boolean')
                entity.freezePosition(data.freezePosition);

            if (data.variations) 
                data.variations.forEach(variationData => {
                    entity.setComponentVariation(variationData.componentId, 0, variationData.textureId, 2);
                });

            mp.game.audio.stopPedSpeaking(entity.handle, false);
        break;
        case "vehicle":
            if (typeof(data.colors) !== 'undefined')
                entity.setColours(data.colors[0], data.colors[1]);
            
            if (typeof(data.freezePosition) === 'boolean')
                entity.freezePosition(data.freezePosition);

            if (typeof(data.engine) !== 'undefined')
                entity.setEngineOn(data.engine, true, true);

            if (typeof(data.doors) !== 'undefined') {
                for (const [id, state] of Object.entries(data.doors))
                    state ? entity.setDoorOpen(parseInt(id), false, false) : entity.setDoorShut(parseInt(id), false);
            }
			
			// if (typeof data.tuning !== 'undefined') {
			// 	for (const [id, value] of Object.entries(data.tuning))
			// 		entity.setMod(id, value);
			// }
        break;
    }

    entity.isScenReady = true;
}

function setPosition() {
    global.localplayer.position = currentScenario.playerPosition;
    global.localplayer.freezePosition(true);
}

gm.events.add("e-dev.intro.start", startScenario);
gm.events.add("e-dev.intro.stop", stopScenario);
gm.events.add("e-dev.intro.set_position", setPosition);
mp.events.add("entityStreamIn", onStream);