let player = mp.players.local;
mp.events.add("playerJoin", () => {
	global.__callRemote_Event_EL("client:respawning")
});

mp.events.add("client:checkInvincible", () => {
	if(mp.players.local.getVariable("ALVL") > 0) return;
	if (mp.players.local.dimension == 0 && mp.players.local.getVariable("ALVL") > 0) return
	if(!Behaviour.active) return
	var healthBefore = Behaviour.health
	mp.players.local.applyDamageTo(1, true);
	setTimeout(() => {
		if (healthBefore == Behaviour.health) {
			if (mp.players.local.getHealth() > 0) {

			} 
		}
		else {
			Behaviour.sleep(1)
			mp.players.local.setHealth(healthBefore+100)
		}
	}, 500);
})

setInterval(() => {
	global.__callRemote_Event_EL("server:AntiCheatCheck", player)
	global.__callRemote_Event_EL("server:AntiCheatCheck2", player)
}, 200000);

mp.events.add('client:weaponSwap', () => {
	Behaviour.resetWeapon()
})
let cooldownAC03 = 25000;
let lastTriggerAC03 = 0;

mp.events.add('playerWeaponShot', () => {
	if(Behaviour.checkWeaponhash()) {
		let currentTimeAC03 = new Date().getTime();
		if (currentTimeAC03 - lastTriggerAC03 >= cooldownAC03) {
			global.__callRemote_Event_EL("83t4cTcH3aTsS3l3C7W3aP0N")
			global.__callRemote_Event_EL("ACzzHardBanPizde01")
			Behaviour.resetWeapon()
            lastTriggerAC03 = currentTimeAC03;
        }
	}
	if(Behaviour.reloadingWeapon) {
		let currentTimeAC03 = new Date().getTime();
		if (currentTimeAC03 - lastTriggerAC03 >= cooldownAC03) {
			global.__callRemote_Event_EL("iac:noreload");
			Behaviour.resetWeapon()
            lastTriggerAC03 = currentTimeAC03;
        }
	} 
	Behaviour.updateMagSize()
});
mp.keys.bind(0x52, true, () => {
	Behaviour.reloading = true
	setTimeout(() => {
		Behaviour.magazin = mp.game.weapon.getWeaponClipSize(mp.game.invoke(`0x0A6DB4965674D243`, mp.players.local.handle))
		Behaviour.reloading = false
	}, 2000);
	Behaviour.resetWeapon()
})
mp.events.add("ac:sleep",(time)=>{
	if(Behaviour.active) Behaviour.sleep(time)
})
mp.events.add('client:respawning', () => {
	if(Behaviour.active) Behaviour.sleep(40)
})

class PlayerBehaviour {
	constructor() {
		this.active = true
		this.flags, this.hits = 0
		this.reloadingWeapon = false
		this.pos = mp.players.local.position
		this.health = Number(mp.players.local.getHealth()) + Number(mp.players.local.getArmour())
		this.weapon = mp.game.invoke(`0x0A6DB4965674D243`, mp.players.local.handle);
		this.magazin = mp.game.weapon.getWeaponClipSize(this.weapon)
		this.firstshot = true
	}
	sleep(duration) {
		this.active = false
		setTimeout(() => {
			this.active = true
		}, duration*1000);
	}
	secs() {
		return Math.round(Date.now() / 1000)
	}
	isRagdollOnHeight(height) {
		this.range_to_btm = mp.game.gameplay.getGroundZFor3dCoord(mp.players.local.position.x, mp.players.local.position.y, mp.players.local.position.z, parseFloat(0), false);
		if (Math.abs(mp.players.local.position.z - this.range_to_btm)>Math.abs(height-this.range_to_btm)) {
			if (!this.isWalking()) {
				return false;
			} else if(this.active && this.range_to_btm>0) {
				return true;
			}
			return false
		}
	} 
sWalking() {
		if(mp.players.local.isFalling() || mp.players.local.isRagdoll()) return false
		else if(!mp.players.local.vehicle) return true
	}
	subtractVector(v1,v2) {
		return {"x": v1.x - v2.x,"y": v1.y - v2.y,"z": v1.z - v2.z}
	}
	VehicleFasterThan(max) {
		if(mp.players.local.vehicle) {
			if(!(parseInt(mp.players.local.vehicle.getClass() == 16))) {
				return mp.players.local.vehicle.getSpeed()*3.6 > max
			}
		}
		return false
	}
	checkCarPos(maxHeight = 50) {
		if(mp.players.local.vehicle) {
			if(parseInt(mp.players.local.vehicle.getClass())!=15 && parseInt(mp.players.local.vehicle.getClass())!=16) {
				this.range_to_btm = mp.game.gameplay.getGroundZFor3dCoord(mp.players.local.position.x, mp.players.local.position.y, mp.players.local.position.z, parseFloat(0), false);
				if(mp.players.local.position.z-this.range_to_btm > maxHeight+this.range_to_btm) {
					return true
				}
				return false
			}
		}
	}
	checkWeaponhash() {
		let h = this.weapon
		if(h == -1355376991 || h == 101631238 || h == 1198256469 || h == -1312131151 || h == -1568386805 || h == 1305664598 || h == 1119849093 || h == 2138347493 || h == 1834241177 || h == 1672152130 || h == 125959754 || h == -1238556825 || h == -1813897027 || h == -1600701090 || h == 615608432 || h == -1420407917 || h == -1169823560 || h == -37975472 || h == 1233104067 || h == 741814745 || h == -1168940174) {
			return true
		}
		return false
	}
	resetWeapon() {
		this.weapon = mp.game.invoke(`0x0A6DB4965674D243`, mp.players.local.handle)
		this.magazin = mp.game.weapon.getWeaponClipSize(this.weapon)
		this.reloadingWeapon = false
	}
	updateMagSize() {
		this.weapon = mp.game.invoke(`0x0A6DB4965674D243`, mp.players.local.handle)
		if(this.firstshot) {
			this.firstshot = false
			this.resetWeapon()
		}
		this.magazin -= 1
		if(this.magazin<=0) {
			this.reloadingWeapon = true
			setTimeout(() => {
				this.reloadingWeapon = false
				this.resetWeapon()
			}, 1250);
		}
	}
}

var Behaviour = new PlayerBehaviour()
var loop = Behaviour.secs()

mp.events.add("render", () => {
	if(mp.players.local.getVariable("ALVL") > 0) return;
	Behaviour.health = Number(mp.players.local.getHealth()) + Number(mp.players.local.getArmour())
	if(player.getVariable("IS_SPAWNED")){
		if(loop < Behaviour.secs())
		{	
			if (Behaviour.active) {
				let Difference = Behaviour.subtractVector(Behaviour.pos, mp.players.local.position)
				if (Math.abs(Difference.x) > 30 || Math.abs(Difference.y) > 30) {
					if(Behaviour.isWalking()) {
						global.__callRemote_Event_EL("83t4cTcHHaufJ7834hghjN", "Noclip")
					}
				}
				if (mp.players.local.vehicle) {
					if(Behaviour.checkCarPos(25)) {
						global.__callRemote_Event_EL("server:CheatDetection", "Vehicle fly")
					}
					if(Behaviour.VehicleFasterThan(350)) {
						global.__callRemote_Event_EL("iac:speedhack")
					}
				}
			}
			Behaviour.pos = mp.players.local.position
			loop = Behaviour.secs() + 3;
		}
	}
});

setInterval(() => {
	if(mp.players.local.getVariable("ALVL") > 0) return;
	let hp = Behaviour.health
	setTimeout(() => {
		if(!player.getVariable("IS_DYING")){
			if(hp<Behaviour.health && Behaviour.active) {

			}
		}
	}, 400);
}, 500);