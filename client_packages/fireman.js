const gameplayCamera = mp.cameras.new("gameplay");
var isPlayerFireman = false;
const streamedFireObjectList = new Set();
class FireObject {
  constructor(a, b, c) {
    this.id = a;
    this.type = b;
    this.position = c.position;
    this.object = c;
    this.object.notifyStreaming = true;
    this.object.__fireObject = this;
    this.fireFxId = -1;
    if (0 !== this.object.handle) {
      this.object.setCollision(false, true);
      streamedFireObjectList.add(this);
      checkStreamerInterval();
    }
  }
  getScale() {
    switch (this.type) {
      case 1:
        return .7;
      case 2:
        return 1.2;
    }
    return 1;
  }
  getDamageDist() {
    switch (this.type) {
      case 1:
        return 1.1;
      case 2:
        return 1.8;
    }
    return 1;
  }
  getTimeToRemove() {
    switch (this.type) {
      case 1:
        return 900;
      case 2:
        return 1700;
    }
    return 1;
  }
}
var streamerInterval = null;
const checkStreamerInterval = () => {
  if (null !== streamerInterval) {
    clearInterval(streamerInterval);
    streamerInterval = null;
  }
  if (!(0 === streamedFireObjectList.size)) {
    streamerInterval = setInterval(async () => {
      const a = mp.players.local;
      const {
        x: b,
        y: c,
        z: d
      } = a.position;
      let e = false;
      for (const a of streamedFireObjectList) {
        if (!mp.objects.exists(a.object)) {
          if (-1 !== a.fireFxId) {
            mp.game.graphics.removeParticleFx(a.fireFxId, false);
            a.fireFxId = -1;
          }
          streamedFireObjectList.delete(a);
          if (0 === streamedFireObjectList.size) {
            return void checkStreamerInterval();
          }
          continue;
        }
        const f = mp.dist(b, c, d, a.position.x, a.position.y, a.position.z);
        if (-1 !== a.fireFxId) {
          if (f > 100) {
            mp.game.graphics.removeParticleFx(a.fireFxId, false);
            a.fireFxId = -1;
          } else if (!isPlayerFireman && f < a.getDamageDist()) {
            /*if (!global.actionAntiFlood("server_fire_damage", 1100)) {
              mp.events.callRemote("server_fire_damage");
            }*/
            const a = mp.game.fire.startScriptFire(b, c, d, 0, false);
            setTimeout(() => {
              mp.game.fire.removeScriptFire(a);
            }, 500);
          }
        } else if (f < 100) {
          if (!e && (e = true, !mp.game.streaming.hasNamedPtfxAssetLoaded("core"))) {
            for (mp.game.streaming.requestNamedPtfxAsset("core"); !mp.game.streaming.hasNamedPtfxAssetLoaded("core");) {
              await mp.game.waitAsync(0);
            }
          }
          mp.game.graphics.setPtfxAssetNextCall("core");
          a.fireFxId = mp.game.graphics.startParticleFxLoopedAtCoord("fire_wrecked_plane_cockpit", a.position.x, a.position.y, a.position.z, 0, 0, 0, a.getScale(), true, true, true, false);
        }
      }
      if (e) {
        mp.game.streaming.removeNamedPtfxAsset("core");
      }
    }, 500);
  }
};
mp.events.add("entityStreamIn", function (a) {
  if (a.__fireObject != null) {
    a.setCollision(false, true);
    streamedFireObjectList.add(a.__fireObject);
    checkStreamerInterval();
  }
});
mp.events.add("entityStreamOut", function (a) {
  if (a.__fireObject != null) {
    if (-1 !== a.__fireObject.fireFxId) {
      mp.game.graphics.removeParticleFx(a.__fireObject.fireFxId, false);
      a.__fireObject.fireFxId = -1;
    }
    streamedFireObjectList.delete(a.__fireObject);
    checkStreamerInterval();
  }
});
let loadDataFirst = false;
setTimeout(() => {
  mp.objects.forEach(a => {
    const b = a.getVariable("ofo");
    if (b) {
      const c = b.split("_");
      new FireObject(parseInt(c[0]), parseInt(c[1]), a);
    }
  });
  loadDataFirst = true;
}, 5e3);
mp.events.addDataHandler("ofo", (a, b) => {
  if (loadDataFirst) {
    const c = b.split("_");
    new FireObject(parseInt(c[0]), parseInt(c[1]), a);
  }
});
let firemanWorkFxId = -1;
let fireObjectStartRemove = null;
let fireObjectRemoveTime = 0;
let fireObjectRemoveLastTime = 0;
let firemanSyncLast = 0;
let fireextinguisherLastShootPos = new mp.Vector3(0, 0, 0);
let fireextinguisherLastShootTime = 0;
const eventRenderFiremanWork = async () => {
  const a = mp.players.local;
  if (a.vehicle) {
    return void mp.game.controls.disableControlAction(0, 68, true);
  }
  const b = new Date().getTime();
  let c = null;
  let d = 0;
  let e = null;
  let f = null;
  let g = 10;
  let h = 0;
  const i = 101631238 === global.getPlayerCurrentWeaponData().weapon;
  if (i) {
    const {
      x: b,
      y: c,
      z: d
    } = a.position;
    mp.vehicles.forEachInStreamRange(a => {
      if (a.getVariable("firemanVeh")) {
        const e = mp.dist(b, c, d, a.position.x, a.position.y, a.position.z);
        if (e < g) {
          f = a;
          h = f.getVariable("water") || 0;
          g = e;
        }
      }
    });
  }
  if (i && f && 0 < h && mp.game.player.isFreeAiming()) {
    mp.game.controls.disableControlAction(0, 24, true);
    mp.game.controls.disableControlAction(1, 24, true);
    mp.game.controls.disableControlAction(0, 257, true);
    if (-1 === firemanWorkFxId) {
      mp.attachmentMngr.addClient(a, mp.game.joaat("prop_hose_nozzle"));
      if (!mp.game.streaming.hasNamedPtfxAssetLoaded("core")) {
        for (mp.game.streaming.requestNamedPtfxAsset("core"); !mp.game.streaming.hasNamedPtfxAssetLoaded("core");) {
          await mp.game.waitAsync(0);
        }
      }
      mp.game.graphics.setPtfxAssetNextCall("core");
      firemanWorkFxId = mp.game.graphics.startParticleFxLoopedOnPedBone("water_cannon_jet", a.handle, .12, .3, .03, 20, 190, -35, 6286, 1, false, false, false);
      mp.game.streaming.removeNamedPtfxAsset("core");
    }
    const g = gameplayCamera.getCoord();
    const h = gameplayCamera.getDirection();
    const i = new mp.Vector3(20 * h.x + g.x, 20 * h.y + g.y, 20 * h.z + g.z);
    const j = mp.raycasting.testPointToPoint(g, i, mp.players.local, 31);
    const k = j && j.position ? j.position : new mp.Vector3(i.x, i.y, mp.game.gameplay.getGroundZFor3dCoord(i.x, i.y, i.z + 1, 0, false));
    mp.game.graphics.drawMarker(28, k.x, k.y, k.z, 0, 0, 0, 0, 0, 0, .5, .5, .5, 255, 0, 0, 100, false, false, 2, false, "", "", false);
    c = k;
    d = 2;
    e = f;
    if (firemanSyncLast + 450 < b) {
      firemanSyncLast = b;
      mp.events.callRemote("server_fireman_sync");
    }
  } else {
    if (i) {
      if (f) {
        if (0 < h) {
          mp.game.graphics.drawText("Вы можете использовать воду для тушения пожара ( ПКМ )", [.5, .9], {
            font: 4,
            centre: true,
            color: [255, 255, 255, 255],
            scale: [.4, .4],
            outline: false
          });
        } else {
          mp.game.graphics.drawText("Вам нужно заправить машину водой", [.5, .9], {
            font: 4,
            centre: true,
            color: [255, 255, 255, 255],
            scale: [.4, .4],
            outline: false
          });
        }
      } else {
        let b = false;
        const {
          x: c,
          y: d,
          z: e
        } = a.position;
        mp.vehicles.forEachInStreamRange(a => {
          if (!b && a.getVariable("firemanVeh")) {
            const f = mp.dist(c, d, e, a.position.x, a.position.y, a.position.z);
            if (100 > f) {
              b = true;
            }
          }
        });
        if (!b) {
          mp.game.controls.disableControlAction(0, 24, true);
          mp.game.controls.disableControlAction(1, 24, true);
          mp.game.controls.disableControlAction(0, 257, true);
          mp.game.graphics.drawText("Вы должны быть около пожарной машины", [.5, .9], {
            font: 4,
            centre: true,
            color: [255, 255, 255, 255],
            scale: [.4, .4],
            outline: false
          });
        }
      }
    }
    if (-1 !== firemanWorkFxId) {
      mp.attachmentMngr.removeFor(a, mp.game.joaat("prop_hose_nozzle"));
      mp.game.graphics.removeParticleFx(firemanWorkFxId, false);
      firemanWorkFxId = -1;
    }
    if (fireextinguisherLastShootTime + 100 > b) {
      c = fireextinguisherLastShootPos;
      d = 1;
    }
  }
  if (c) {
    let a = null;
    let f = 1.5;
    for (const b of streamedFireObjectList) {
      const d = mp.dist(c.x, c.y, c.z, b.position.x, b.position.y, b.position.z);
      if (d < f) {
        a = b;
        f = d;
      }
    }
    if (null == a) {
      return;
    }
    if (a !== fireObjectStartRemove) {
      fireObjectStartRemove = a;
      fireObjectRemoveTime = 0;
      fireObjectRemoveLastTime = b;
    } else if (fireObjectRemoveLastTime + 2500 > b) {
      fireObjectRemoveLastTime = b;
      fireObjectRemoveTime += d;
      if (fireObjectRemoveTime >= a.getTimeToRemove()) {
        fireObjectRemoveTime = 0;
        mp.events.callRemote("server_fire_remove", a.id, e);
        global.discordUpdate("Тушит пожар", 120);
      }
      const f = mp.game.graphics.world3dToScreen2d(c.x, c.y, c.z);
      if (f) {
        mp.game.graphics.drawRect(f.x, f.y, 0.032, 0.008, 0, 0, 0, 200);
        mp.game.graphics.drawRect(f.x, f.y, .03, .006, 41, 66, 78, 255);
        mp.game.graphics.drawRect(f.x - 0.015 * (1 - fireObjectRemoveTime / a.getTimeToRemove()), f.y, .03 * (fireObjectRemoveTime / a.getTimeToRemove()), .006, 48, 108, 135, 200);
      }
    } else {
      fireObjectRemoveTime = 0;
      fireObjectRemoveLastTime = b;
    }
  }
};
let firemanFireextinguisherSyncLast = 0;
const eventPlayerWeaponShotFiremanWork = a => {
  if (101631238 === mp.game.invoke("0x0A6DB4965674D243", mp.players.local.handle) && a) {
    const b = new Date().getTime();
    if (firemanFireextinguisherSyncLast + 450 < b) {
      firemanFireextinguisherSyncLast = b;
      mp.events.callRemote("server_fireman_fireext_sync");
    }
    fireextinguisherLastShootPos = a;
    fireextinguisherLastShootTime = b;
  }
};
mp.events.add("client_fireman_startWork", () => {
  if (!isPlayerFireman) {
    isPlayerFireman = true;
    mp.events.add("render", eventRenderFiremanWork);
    mp.events.add("playerWeaponShot", eventPlayerWeaponShotFiremanWork);
    global.mainMenuItems.set("Список вызовов", () => {
      mp.events.callRemote("server_fireman_checkList");
    });
    global.mainMenuItems.set("Достать огнетушитель", () => {
      mp.events.callRemote("server_fireman_takeFireextinguisher");
    });
    global.mainMenuItems.set("Убрать огнетушитель", () => {
      mp.events.callRemote("server_fireman_dropFireextinguisher");
    });
    mp.events.call("client_player_setJobId", 3);
  }
});
mp.events.add("client_fireman_endWork", () => {
  if (isPlayerFireman) {
    isPlayerFireman = false;
    mp.events.remove("render", eventRenderFiremanWork);
    mp.events.remove("playerWeaponShot", eventPlayerWeaponShotFiremanWork);
    global.mainMenuItems.delete("Список вызовов");
    global.mainMenuItems.delete("Достать огнетушитель");
    global.mainMenuItems.delete("Убрать огнетушитель");
    mp.events.call("client_player_setJobId", -1);
  }
});
mp.events.add("fireman.sync", async a => {
  const b = mp.players.atRemoteId(a);
  if (b && 0 !== b.handle && (b.firemanSyncLast = new Date().getTime(), !b.firemanSyncTimer)) {
    if (!mp.game.streaming.hasNamedPtfxAssetLoaded("core")) {
      for (mp.game.streaming.requestNamedPtfxAsset("core"); !mp.game.streaming.hasNamedPtfxAssetLoaded("core");) {
        await mp.game.waitAsync(0);
      }
    }
    if (!mp.players.exists(b) || 0 === b.handle) {
      return void mp.game.streaming.removeNamedPtfxAsset("core");
    }
    mp.game.graphics.setPtfxAssetNextCall("core");
    const a = mp.game.graphics.startParticleFxLoopedOnPedBone("water_cannon_jet", b.handle, .12, .3, .03, 20, 190, -35, 6286, 1, false, false, false);
    b.firemanSyncTimer = setInterval(() => {
      if (!mp.players.exists(b) || 0 === b.handle || 1e3 < new Date().getTime() - b.firemanSyncLast) {
        mp.game.graphics.removeParticleFx(a, false);
        clearInterval(b.firemanSyncTimer);
        return void delete b.firemanSyncTimer;
      }
    }, 100);
    mp.game.streaming.removeNamedPtfxAsset("core");
  }
});
mp.events.add("fireman.ext.sync", async a => {
  const b = mp.players.atRemoteId(a);
  if (b && 0 !== b.handle && (b.firemanSyncLast = new Date().getTime(), !b.firemanSyncTimer)) {
    if (!mp.game.streaming.hasNamedPtfxAssetLoaded("core")) {
      for (mp.game.streaming.requestNamedPtfxAsset("core"); !mp.game.streaming.hasNamedPtfxAssetLoaded("core");) {
        await mp.game.waitAsync(0);
      }
    }
    if (!mp.players.exists(b) || 0 === b.handle) {
      return void mp.game.streaming.removeNamedPtfxAsset("core");
    }
    mp.game.graphics.setPtfxAssetNextCall("core");
    const a = mp.game.graphics.startParticleFxLoopedOnPedBone("weap_extinguisher", b.handle, 0, 0, 0, 88, 290, 120, 6286, .8, false, false, false);
    const c = mp.game.graphics.startParticleFxLoopedOnPedBone("weap_extinguisher", b.handle, 0, 0, 0, 88, 290, 120, 6286, .8, false, false, false);
    const d = mp.game.graphics.startParticleFxLoopedOnPedBone("weap_extinguisher", b.handle, 0, 0, 0, 88, 290, 120, 6286, .8, false, false, false);
    b.firemanSyncTimer = setInterval(() => {
      if (!mp.players.exists(b) || 0 === b.handle || 1e3 < new Date().getTime() - b.firemanSyncLast) {
        mp.game.graphics.removeParticleFx(a, false);
        mp.game.graphics.removeParticleFx(c, false);
        mp.game.graphics.removeParticleFx(d, false);
        clearInterval(b.firemanSyncTimer);
        return void delete b.firemanSyncTimer;
      }
    }, 100);
    mp.game.streaming.removeNamedPtfxAsset("core");
  }
});
mp.attachmentMngr.register("prop_hose_nozzle", "prop_hose_nozzle", 28422, new mp.Vector3(.13, .3, -.03), new mp.Vector3(10, -80, 0));