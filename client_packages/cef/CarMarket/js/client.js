mp.events.add("open:carmarket::client", () => {
  CarMarket = mp.browsers.new("package://cef/CarMarket/index.html");
  CarMarket.execute(`carmarket.Open()`);
  CarMarket.execute(`carmarket.carmodel='${carmodel}'`);
  CarMarket.execute(`carmarket.carmarketmodel='${carmarketmodel}'`);
  CarMarket.execute(`carmarket.carmarketseller='${carmarketmodel}'`);
  CarMarket.execute(`carmarket.carmarketprice=${carmarketprice}`);
  CarMarket.execute(`carmarket.carmarketspec1=${carmarketspec1}`);
  CarMarket.execute(`carmarket.carmarketspec2=${carmarketspec2}`);
  CarMarket.execute(`carmarket.carmarketspec3=${carmarketspec3}`);
  CarMarket.execute(`carmarket.carmarketspec4=${carmarketspec4}`);
  CarMarket.execute(`carmarket.carmarketspec5=${carmarketspec5}`);
  CarMarket.execute(`carmarket.carmarketdef1=${carmarketdef1}`);
  CarMarket.execute(`carmarket.carmarketdef2=${carmarketdef2}`);
});

mp.events.add("close:carmarket::client", () => {
  CarMarket.execute(`carmarket.Close()`);
  CarMarket.destroy();
});

