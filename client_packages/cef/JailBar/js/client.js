global.checker1 = {
  menuOpen: false,
}

mp.events.add("start:JailBar::client", (admins, reason) => {
  JailBar = mp.browsers.new("package://cef/JailBar/index.html");
  global.checker1.menuOpen = true;

  JailBar.execute(`jail.jailadmin='${admins}'`);
  JailBar.execute(`jail.jailreason='${reason}'`);
});

mp.events.add("stop:JailBar::client", () => {
 if (global.checker1.menuOpen) {
  JailBar.destroy();
 }
});

mp.events.add("update:JailTime::client", (time) => {
  if (global.checker1.menuOpen) {
  JailBar.execute(`jail.jailtime='${time}'`);
  }
});


