const HPAR = mp.browsers.new("package://cef/HealthArmorSystem/index.html");

mp.events.add("start:HPAR::client", (hp, ar) => {  
   HPAR.execute(`app.Open()`);
   HPAR.execute(`app.hp='${hp}'`);
   HPAR.execute(`app.ar='${ar}'`);
});

gm.events.add('client:close::HPAR', () => {
    HPAR.execute(`app.Close()`);
});

gm.events.add('client:show::HPAR', () => {
    HPAR.execute(`app.Open()`);
});

mp.events.add("update:HP::client", (hp) => {
   HPAR.execute(`app.hp='${hp}'`);
});

mp.events.add("update:AR::client", (ar) => {
   HPAR.execute(`app.ar='${ar}'`);
});


