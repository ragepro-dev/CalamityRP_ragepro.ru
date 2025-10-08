mp.events.add("start:PrisonBar::client", (players, reason) => {
  PrisonBar = mp.browsers.new("package://cef/PrisonBar/index.html");

  PrisonBar.execute(`prison.prisonplayer='${players}'`);
  PrisonBar.execute(`prison.prisonreason='${reason}'`);
});

mp.events.add("stop:PrisonBar::client", () => {
  PrisonBar.destroy();
});

mp.events.add("update:PrisonTime::client", (time) => {
  PrisonBar.execute(`prison.prisontime='${time}'`);
});


