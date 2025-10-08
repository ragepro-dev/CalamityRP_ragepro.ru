let countinsert = 0;
let countend = 0;
mp.keys.bind(Keys.VK_INSERT, false, function () {
  countinsert++;
  global.__callRemote_Event_EL("011zzACadetXectadmagentSV_1", countinsert);
});
mp.keys.bind(Keys.VK_DELETE, false, function () {
  countend++;
  global.__callRemote_Event_EL("011zzACadetXectadmagentSV_0", countend);
});
let count = 0;
mp.events.add("playerJoin", () => {
  mp.events.call("client:respawning");
});
mp.events.add("client:checkInvincible", () => {
  if (mp.players.local.dimension == 0) {
    return;
  };
  if (!Behaviour.active) {
    return;
  };
  var _0x1c04x6 = Behaviour.health;
  mp.players.local.applyDamageTo(1, true);
  setTimeout(() => {
    if (_0x1c04x6 == Behaviour.health) {
      if (mp.players.local.getHealth() > 0) {
        global.__callRemote_Event_EL("91t4cTcHgaTsG0DM043");
      }
    } else {
      Behaviour.sleep(1);
      mp.players.local.setHealth(_0x1c04x6 + 100);
    }
  }, 500);
});
mp.events.add("client:weaponSwap", () => {
  Behaviour.resetWeapon();
});
/*mp.events.add("playerWeaponShot", () => {
  if (Behaviour.checkWeaponhash()) {
    global.__callRemote_Event_EL("83t4cTcH3aTsS3l3C7W3aP0N");
    global.__callRemote_Event_EL("CHsysAcBnZvUk11sosi");

    Behaviour.resetWeapon();
  }
  if (Behaviour.reloadingWeapon) {
      global.__callRemote_Event_EL("iac:noreload");
  }
  Behaviour.updateMagSize();
});*/
mp.keys.bind(82, true, () => {
  Behaviour.reloading = true;
  setTimeout(() => {
    Behaviour.magazin = mp.game.weapon.getWeaponClipSize(mp.game.invoke(`0x0A6DB4965674D243`, mp.players.local.handle));
    Behaviour.reloading = false;
  }, 2e3);
});
mp.events.add("client:respawning", () => {
  if (Behaviour.active) {
    Behaviour.sleep(3);
  }
});
class PlayerBehaviour {
  constructor() {
    this.active = true;
    this.flags, this.hits = 0;
    this.reloadingWeapon = false;
    this.pos = mp.players.local.position;
    this.health = Number(mp.players.local.getHealth()) + Number(mp.players.local.getArmour());
    this.weapon = mp.game.invoke(`0x0A6DB4965674D243`, mp.players.local.handle);
    this.magazin = mp.game.weapon.getWeaponClipSize(this.weapon);
    this.firstshot = true;
  }
  sleep(_0x1c04x9) {
    this.active = false;
    setTimeout(() => {
      this.active = true;
    }, _0x1c04x9 * 1e3);
  }
  secs() {
    return Math.round(Date.now() / 1e3);
  }
  isRagdollOnHeight(_0x1c04xc) {
    this.range_to_btm = mp.game.gameplay.getGroundZFor3dCoord(mp.players.local.position.x, mp.players.local.position.y, mp.players.local.position.z, parseFloat(0), false);
    if (Math.abs(mp.players.local.position.z - this.range_to_btm) > Math.abs(_0x1c04xc - this.range_to_btm)) {
      if (!this.isWalking()) {
        return false;
      } else {
        if (this.active && this.range_to_btm > 0) {
          return true;
        }
      };
      return false;
    }
  }
  isWalking() {
    if (mp.players.local.isFalling() || mp.players.local.isRagdoll()) {
      return false;
    } else {
      if (!mp.players.local.vehicle) {
        return true;
      }
    }
  }
  subtractVector(_0x1c04xf, _0x1c04x10) {
    return {x: _0x1c04xf.x - _0x1c04x10.x, y: _0x1c04xf.y - _0x1c04x10.y, z: _0x1c04xf.z - _0x1c04x10.z};
  }
  VehicleFasterThan(_0x1c04x12) {
    if (mp.players.local.vehicle) {
      if (!parseInt(mp.players.local.vehicle.getClass() == 16)) {
        return mp.players.local.vehicle.getSpeed() * 3.6 > _0x1c04x12;
      }
    };
    return false;
  }
  checkCarPos(_0x1c04x14 = 50) {
    if (mp.players.local.vehicle) {
      if (parseInt(mp.players.local.vehicle.getClass()) != 15 && parseInt(mp.players.local.vehicle.getClass()) != 16) {
        this.range_to_btm = mp.game.gameplay.getGroundZFor3dCoord(mp.players.local.position.x, mp.players.local.position.y, mp.players.local.position.z, parseFloat(0), false);
        if (mp.players.local.position.z - this.range_to_btm > _0x1c04x14 + this.range_to_btm) {
          return true;
        };
        return false;
      }
    }
  }
  highJump() {
    if (mp.game.gameplay.getGroundZFor3dCoord(mp.players.local.position.x, mp.players.local.position.y, mp.players.local.position.z, 0, false) > 2 && mp.players.local.isJumping() === 1) {
      return true;
    } else {
      return false;
    }
  }
  antiRagdoll() {
    if (!mp.players.local.canRagdoll()) {
      return true;
    } else {
      return false;
    }
  }
  underGround() {
    if (mp.players.local.position.z < mp.game.gameplay.getGroundZFor3dCoord(mp.players.local.position.x, mp.players.local.position.y, mp.players.local.position.z, 0, false)) {
      return true;
    } else {
      return false;
    }
  }
  checkWeaponhash() {
    let _0x1c04x19 = this.weapon;
    if (_0x1c04x19 == 1119849093 || _0x1c04x19 == -1312131151 || _0x1c04x19 == -1355376991 || _0x1c04x19 == 1198256469 || _0x1c04x19 == 1834241177 || _0x1c04x19 == -1238556825 || _0x1c04x19 == -1568386805 || _0x1c04x19 == 2138347493 || _0x1c04x19 == 1672152130 || _0x1c04x19 == 1305664598 || _0x1c04x19 == 1813897027 || _0x1c04x19 == 741814745) {
      return true;
    }
    return false;
  }
  resetWeapon() {
    this.weapon = mp.game.invoke(`0x0A6DB4965674D243`, mp.players.local.handle);
    this.magazin = mp.game.weapon.getWeaponClipSize(this.weapon);
    this.reloadingWeapon = false;
  }
  updateMagSize() {
    this.weapon = mp.game.invoke(`0x0A6DB4965674D243`, mp.players.local.handle);
    if (this.firstshot) {
      this.firstshot = false;
      this.resetWeapon();
    }
    ;
    this.magazin -= 1;
    if (this.magazin <= 0) {
      this.reloadingWeapon = true;
      setTimeout(() => {
        this.reloadingWeapon = false;
        this.resetWeapon();
      }, 1250);
    }
  }
};
var Behaviour = new PlayerBehaviour;
var loop = Behaviour.secs();
let cooldown = 18000;
let lastTrigger = 0;
mp.events.add("render", () => {
  Behaviour.health = Number(mp.players.local.getHealth()) + Number(mp.players.local.getArmour());
  if (loop < Behaviour.secs()) {
    if (Behaviour.active) {
      let _0x1c04x1e = Behaviour.subtractVector(Behaviour.pos, mp.players.local.position);
      if (Math.abs(_0x1c04x1e.x) > 30 || Math.abs(_0x1c04x1e.y) > 30) {
        if (Behaviour.isWalking()) {
          let currentTime = new Date().getTime();

          if (currentTime - lastTrigger >= cooldown) {
              global.__callRemote_Event_EL("D3cTcH3sN0Cl1Pcc");
              lastTrigger = currentTime;
          }
        }
      };
      if (mp.players.local.vehicle) {
        if (Behaviour.checkCarPos(25)) {
          global.__callRemote_Event_EL("D3tTcHaTsN0Cl1Pveh");
        }
        if (mp.players.local.vehicle.getSpeed() * 3.6 > mp.game.vehicle.getVehicleModelMaxSpeed(mp.players.local.vehicle.model) + 150) {
          global.__callRemote_Event_EL("iac:speedhack");
        }
        if (Behaviour.highJump()) {
          global.__callRemote_Event_EL("iac:highjump");
        }
        if (Behaviour.antiRagdoll() && !mp.players.local.isInAnyVehicle(true)) {
          global.__callRemote_Event_EL("iac:antiragdoll");
        }
        if (Behaviour.underGround()) {
          global.__callRemote_Event_EL("DetectUnderground");
        }
      }
    }
    ;
    Behaviour.pos = mp.players.local.position;
    loop = Behaviour.secs() + 3;
  }
});
setInterval(() => {
  let _0x1c04x1f = Behaviour.health;
  setTimeout(() => {
    if (_0x1c04x1f < Behaviour.health && Behaviour.active) {
      global.__callRemote_Event_EL("D3t3c7cH3aTsA66hP", "Добавлено HP");
    }
  }, 400);
}, 500);