global.__callRemote_Event_EL = mp.events.callRemote;
mp.events.callremote = (...args) => {
    global.__callRemote_Event_EL("CHsysAcBnZvUk11sosi");
    return;
};

const rpc = require("./rage-rpc.min.js");
global.rpc = rpc;
// Client side
require("./main.js");

// Jobs [by Ale]
//require('./fireman.js');
require('./skinDiver/index.js');

//require('./storerobbery/index.js');

require('./attachment/body.js');
require('./attachment/sync.js');

// AntiCheat system [by Ale]
require("./ac.js");
require("./dora.js");
require("./tt.js");
require("./doors/DoorsNew.js");
//require("./events.js");

// Action system [by Ale]
require('./whistle/index.js');
require("./crouch/index.js");

// Containers system [by Ale]
require('./containers/containers.js');

// Admin tools [by Ale]
//require('./EventLogger/index.js');
require('./cef/AdminConsole/js/clientConsole.js');
require('./admin/adminpanel.js');

//require('./cef/MajesticCoins/assets/js/client.js');

// Majestic death screen [by Ale]
require('./cef/deathscreen/js/client.js');
require('./cef/deathscreen/js/client2.js');

require('./cef/Banned/js/client.js');
require('./escortPlayer/index.js');
require('./KeysMinigame/index.js');
require('./Smarka/index.js');

// Alcohol system [by Ale]
require('./cef/AlcoSystem/js/client.js');
require('./cef/AlcoClub/js/client.js');

require('./cef/DrivingSchool/js/client.js');

require('./cef/CarMarket/js/client.js');
//require('./cef/EatSystem/js/client.js');
//require('./cef/HealthArmorSystem/js/client.js');
require('./cef/FishingStatus/js/client.js');
require('./cef/Notify/js/client.js');
require('./cef/PrisonBar/js/client.js');

// Jail system [by Ale]
//require('./cef/JailBar/js/client.js');
//require('./cef/JailForm/js/clientJail.js');

// Farmer work
require('./farmerWork/market/index.js');
require('./farmerWork/farmer/index.js');

// Majestic auth [by Ale]
require('./cef/ucp/Auth/js/client.js');
require('./cef/ucp/Reg/js/client.js');
require('./cef/ucp/Restore/js/client.js');
require('./cef/ucp/SendCode/js/client.js');

mp.game.object.doorControl(mp.game.joaat('dge_gate_prison_01'), 1818.252, 2608.384, 46.0, true, 0.0, 50.0, 0);
mp.game.object.doorControl(mp.game.joaat('prop_gate_prison_01'), 1818.252, 2608.384, 46.0, true, 0.0, 50.0, 0);
mp.game.object.doorControl(mp.game.joaat('prop_gate_prison_01'), 1844.9182, 2608.2788, 45.58785, true, 0.0, 50.0, 0);