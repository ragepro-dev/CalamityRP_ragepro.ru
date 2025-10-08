const EatSystem = mp.browsers.new("package://cef/EatSystem/index.html");

mp.events.add("start:EatSystem::client", (eat) => {  
   EatSystem.execute(`app.Open()`);
   EatSystem.execute(`app.eat='${eat}'`);
});

mp.events.add("start:WaterSystem::client", (water) => {  
   EatSystem.execute(`app.water='${water}'`);
});

mp.events.add("update:EatSystem::client", (eat) => {
  EatSystem.execute(`app.eat='${eat}'`);
});

mp.events.add("update:WaterSystem::client", (water) => {
  EatSystem.execute(`app.water='${water}'`);
});

gm.events.add('client:close::EatSystem', () => {
    EatSystem.execute(`app.Close()`);
});

gm.events.add('client:show::EatSystem', () => {
    EatSystem.execute(`app.Open()`);
});


