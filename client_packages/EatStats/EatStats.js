mp.events.add('EatStats', () => {
  if (!loggedin) return;
  global.EatStats = mp.browsers.new('package://cef/EatStats/stats.html');
  global.EatStats.eat = 5;
  global.EatStats.water = 64;
});

mp.keys.bind(Keys.VK_F2, false, () => {
  if (!loggedin || global.isAdmin !== true) return;
  global.EatStats = mp.browsers.new('package://cef/EatStats/stats.html');
  global.EatStats.eat = 5;
  global.EatStats.water = 64;
});

mp.events.add("OpenEatStats", () => {
  mp.events.callRemote('EatStats');
});


