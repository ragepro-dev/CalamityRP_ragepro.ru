const localPlayer = mp.players.local;
global.adminLevel = 0;
global.startALogin = 0;
global.AdminAuthSuccessv2 = false;

mp.events.add("AdminAuthSuccess", () => {
  if (!loggedin || chatActive || global.isAdmin !== true) return;
  let admm = localPlayer.getVariable("ALVL");
  global.AdminConsole.execute(`console_setAdminLevel(${admm});`);
  global.adminLevel = {admm};
  global.AdminAuthSuccessv2 = true;

  mp.events.call("client:ConsoleInitialCommands");
  mp.events.call("client:ConsoleInitialTeleports");
});

mp.events.add("client:ConsoleInitialCommands", () => {
  const commands = [
    //["ban", "Заблокировать игрока.", "p", "t", "r"],
    //["jail", "Посадить игрока в деморган.", "p", "t", "r"]
  ];
  
  global.rpc.triggerBrowser(global.AdminConsole, "client_browser_adminConsole_loadCommand", commands);
});

mp.events.add("client:ConsoleInitialTeleports", () => {
  const teleportList = [
    [
        "Фракции",
        [
            ["EMS", "310.0462, -588.41504, 43.261265"],
            ["GOV", "-549.0864, -197.17351, 38.221066"]
        ]
    ]
  ];

  global.rpc.triggerBrowser(global.AdminConsole, "client_browser_adminConsole_setTeleportMenu", teleportList);
});

mp.events.add("client:AdminPassEnter", e => {
  mp.events.callRemote("server:AdminPassEnter", e);
});

mp.events.add("client.adminConsole.try_getPlayer", (nameOrId) => mp.events.callRemote("server.adminConsole.try_getPlayer", nameOrId));

mp.events.add("client.adminConsole.setPlayerData", (data) => {
	data = typeof data == "string" ? JSON.parse(data) : data;
	global.AdminConsole.call("adminConsole.setPlayerData", data);
});

mp.events.add("client.adminConsole.try_getReportList", () => mp.events.callRemote("server.adminConsole.try_getReportList"));

mp.events.add("client.adminConsole.setReportList", (data) => {
	data = typeof data == "string" ? JSON.parse(data) : data;
	global.AdminConsole.call("adminConsole.setReportList", data);
});

mp.events.add("client.adminConsole.try_getReportData", () => mp.events.callRemote("server.adminConsole.try_getReportData"));

mp.events.add("client.adminConsole.setReportData", (data) => {
	data = typeof data == "string" ? JSON.parse(data) : data;
	global.AdminConsole.call("adminConsole.setReportData", data);
});

mp.events.add("server:AdminPassResponse", () => {
  global.AdminConsole.execute(`adminConsole.console_resolve(true);`);
});

mp.events.add("console_notifyError", e => {
  global.AdminConsole.execute(`adminConsole.notifyError('${e}');`);
  global.AdminConsole.execute(`adminConsole.app.form.pass = "";`);
});

mp.events.add("AdminConsoleChatEvent", e => {
  mp.events.callRemote("server_adminConsole_chat_sendText", e);
});

mp.events.add("client_adminConsole_ALogin", () => {
  global.startALogin = 1;
});

mp.events.add("client_adminConsole_command", (a, b, c, d) => {
  mp.events.callRemote("server_adminConsole_command", a, b, c, d);
});

mp.keys.bind(Keys.VK_OEM_3, false, () => {
  if (!loggedin || chatActive || global.isAdmin !== true) return;
  if (global.startALogin !== 1) return;
  if (!global.isConsoleOpeniiss) {
      if (!global.AdminConsole) {
          global.AdminConsole = mp.browsers.new('package://cef/AdminConsole/index.html');
      }
      global.isConsoleOpeniiss = true;
      global.isConsoleOpen = true;
      global.AdminConsole.execute(`console_toggle();`);
      global.menuOpen();
		global.menuOpenCustom();
  } else {
    if (global.startALogin !== 1) return;
      global.isConsoleOpeniiss = false;
      global.isConsoleOpen = false;
      global.AdminConsole.execute(`console_toggle();`);
      global.menuClose();
		global.menuCloseCustom();
  }
});

global.rpc.register("client_console_getMyCoords", function () {
  const a = localPlayer.vehicle;
  if (a) {
    const {x: b, y: c, z: d} = a.position;
    return {ground: `${b.toFixed(2)}, ${c.toFixed(2)}, ${d.toFixed(2)}`, standart: `${b.toFixed(2)}, ${c.toFixed(2)}, ${d.toFixed(2)}`, rot: a.getHeading().toFixed(2)};
  } else {
    const {x: a, y: b, z: c} = localPlayer.position;
    return {ground: `${a.toFixed(2)}, ${b.toFixed(2)}, ${(c - 1).toFixed(2)}`, standart: `${a.toFixed(2)}, ${b.toFixed(2)}, ${c.toFixed(2)}`, rot: localPlayer.getHeading().toFixed(2), gameData: localPlayer.position};
  }
}), global.rpc.on("client_console_setClothes", function (a) {
  0 >= a.component ? localPlayer.setPropIndex(-1 * a.component, a.id, a.color, true) : localPlayer.setComponentVariation(a.component, a.id, a.color, 2);
}), mp.events.add("client_console_setLocalModel", a => {
  mp.players.local.model = mp.game.joaat(a);
});
var camera = null;
global.rpc.register("client_console_setCameraToPlayer", function (a) {
  var b = localPlayer.position, c = {Angle: localPlayer.getRotation(2).z + (1 == a ? 90 : -90), Dist: 1, Height: 0.6}, d = function (a, b, c) {
    return b *= 0.0174533, a.y += c * Math.sin(b), a.x += c * Math.cos(b), a;
  }(new mp.Vector3(b.x, b.y, b.z + c.Height), c.Angle, c.Dist);
  return camera && camera.destroy(), camera = mp.cameras.new("default", d, new mp.Vector3(0, 0, 0), 80), camera.pointAtCoord(b.x, b.y, b.z), camera.setActive(true), mp.game.cam.renderScriptCams(true, true, 500, true, false), {position: {x: parseFloat(d.x.toFixed(2)), y: parseFloat(d.y.toFixed(2)), z: parseFloat(d.z.toFixed(2))}, point: {x: parseFloat(b.x.toFixed(2)), y: parseFloat(b.y.toFixed(2)), z: parseFloat(b.z.toFixed(2))}};
}), global.rpc.on("client_console_flyCamera", function (a) {
  mp.game.cam.renderScriptCams(false, false, 0, true, false), camera && camera.destroy(), camera = mp.cameras.new("default", new mp.Vector3(parseFloat(a.x), parseFloat(a.y), parseFloat(a.z)), new mp.Vector3(0, 0, 0), 80), camera.pointAtCoord(parseFloat(a.rx), parseFloat(a.ry), parseFloat(a.rz)), camera.setActive(true), mp.game.cam.renderScriptCams(true, true, parseInt(a.d), true, false);
}), global.rpc.on("client_console_setCamera", function (a) {
  camera && (camera.destroy(), camera = mp.cameras.new("default", new mp.Vector3(a.position.x, a.position.y, a.position.z), new mp.Vector3(a.rot.x, a.rot.y, a.rot.z), 60), camera.pointAtCoord(a.point.x, a.point.y, a.point.z), camera.setActive(true), mp.game.cam.renderScriptCams(true, true, 300, true, false));
}), global.rpc.on("client_console_resetCamera", function () {
  mp.game.cam.renderScriptCams(false, false, 0, true, false), camera && (camera.destroy(), camera = null);
}), global.rpc.on("client_console_teleport", function (a) {
  localPlayer.setCoordsNoOffset(a.x, a.y, a.z, false, false, false);
}), mp.keys.bind(116, false, function () {
  if (!(0 >= global.adminLevel)) {
    const a = mp.api.player.getWaypointPosition();
    a && localPlayer.setCoordsNoOffset(a.x, a.y, a.z + 1, false, false, false);
  }
});
let specPlayer = null;
mp.events.add("client_admin_spec", a => {
  mp.events.remove("render", specRenderEvent);
  -1 === a || (specPlayer = mp.players.atRemoteId(a), localPlayer.freezePosition(true), mp.events.add("render", specRenderEvent));
});
mp.events.add("client_weather_setSpecialWeather", a => {
  specialWeather = a, "" == specialWeather ? mp.game.gameplay.setWeatherTypeNowPersist("CLEAR") : mp.game.gameplay.setWeatherTypeNowPersist(specialWeather);
});
const specRenderEvent = () => {
  if (!mp.players.exists(specPlayer)) return global.rpc.triggerClient("clientFunc_notifyError", "Человек вышел из игры"), mp.events.callRemote("server_admin_recon_off"), void mp.events.call("client_admin_spec", -1);
  if (0 === specPlayer.handle) return void (global.actionAntiFlood("server_admin_recon_reset", 1500) && mp.events.callRemote("server_admin_recon_reset", specPlayer.remoteId));
  const {x: a, y: b, z: c} = specPlayer.position;
  localPlayer.freezePosition(true), localPlayer.setCoordsNoOffset(a, b, c + 3, false, false, false), mp.game.invoke("0x8BBACBF51DA047A8", specPlayer.handle);
};
mp.events.add("client_console_startCreateObject", a => {
  global.AdminConsole.execute(`console_toggle();`), mp.events.call("client_mapEditor_startAddObjectClient", "__client_console_endCreateObject", a);
}), mp.events.add("__client_console_endCreateObject", (a, b, c, d, e, f) => {
  if (a === void 0) return global.AdminConsole.execute(`console_toggle();`);
  global.AdminConsole.execute(`console_setLastCreatedObjectCoords(${parseFloat(a.toFixed(2))}, ${parseFloat(b.toFixed(2))}, ${parseFloat(c.toFixed(2))}, ${parseFloat(d.toFixed(2))}, ${parseFloat(e.toFixed(2))}, ${parseFloat(f.toFixed(2))});`), global.AdminConsole.execute(`console_toggle();`);
}), global.rpc.register("client_console_actionObjectGetCoords", () => [mp.players.local.position.x, mp.players.local.position.y, mp.players.local.position.z - 1, mp.players.local.getHeading()]), mp.events.add("client_console_actionObjectTest", (a, b, c, d, e, f) => {
  if (mp.players.local.freezePosition(true), mp.players.local.setCollision(true, true), mp.players.local.setHeading(d), mp.players.local.setCoordsNoOffset(a, b, c, false, false, false), "" !== e) {
    if (!mp.game.streaming.hasAnimDictLoaded(e)) for (mp.game.streaming.requestAnimDict(e); !mp.game.streaming.hasAnimDictLoaded(e);) mp.game.wait(0);
    mp.players.local.taskPlayAnim(e, f, 1, 0, -1, 1, 1, false, false, false);
  }
}), mp.events.add("client_console_actionObjectReset", () => {
  mp.players.local.freezePosition(false), mp.players.local.setCollision(true, false), mp.players.local.clearTasksImmediately();
}), mp.events.add("c_admin_report", (a, b, c, d, e) => {
  if (global.AdminAuthSuccessv2) {
  let f = "";
  1 === d ? f = " !{03FC49}[МЕДИА] " : 2 == d && (f = " !{03FC49}[ЛИДЕР] "), global.AdminConsole.execute(`console_reportNewMessage(${b}, '${escape(c)}', '${escape(e)}');`), mp.gui.chat.push(`!{EE2B4C}[Репорт ${a}]${f}!{C9BE3C}${c}[${b}]: !{FFFFFF}${e}`);
  }
}), mp.events.add("c_admin_report_a", (a, b, c, d) => {
  if (global.AdminAuthSuccessv2) {
  global.AdminConsole.execute(`console_reportNewMessage(${a}, '${escape(c)}', '${escape(d)}');`), mp.gui.chat.push(`!{EE2B4C}[Ответ] !{C9BE3C}[A]${c} -> ${b}[${a}]: !{FFFFFF}${d}`);
  }
}), mp.events.add("c_admin_notify", (a, b) => {
  if (global.AdminAuthSuccessv2) {
  global.AdminConsole.execute(`console_notify('${escape(a)}', '${escape(b)}');`);
  }
}), mp.events.add("c_admin_chat", a => {
  if (global.AdminAuthSuccessv2) {
  global.AdminConsole.execute(`console_adminChat('${escape(a)}');`);
  }
}), mp.events.add("c_admin_log", a => {
  if (global.AdminAuthSuccessv2) {
  global.AdminConsole.execute(`console_adminLog('${escape(`[${c(b[0])}:${c(b[1])}:${c(b[2])}] ${a}`)}');`);
  }
}), mp.events.add("c_admin_clog", (a) => {
  if (global.AdminAuthSuccessv2) {
  global.AdminConsole.execute(`console_adminLog('${escape(`${a}`)}');`);
  }
}), mp.events.add("c_admin_klog", (a) => {
  if (global.AdminAuthSuccessv2) {
  global.AdminConsole.execute(`console_adminKillLog('${escape(`${a}`)}');`);
  }
}), mp.events.add("c_admin_alog", (a) => {
  if (global.AdminAuthSuccessv2) {
  1 === d && global.AdminConsole.execute(`console_playerAuthLog('${escape(`${a}`)}');`);
  }
}), mp.events.add("c_admin_cheatl", (a) => {
  if (global.AdminAuthSuccessv2) {
  global.AdminConsole.execute(`console_antiCheatLog('${escape(`${a}`)}');`);
  }
});