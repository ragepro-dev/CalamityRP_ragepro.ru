const browser = mp.browsers.new(`http://package/interface/modules/TradeProps/index.html`);

function Open(name, isOwner, data) {
	global.menuOpen();
	browser.execute(`app.Open('${name}', ${isOwner}, ${data})`);
}	

function Close() {
	global.menuClose();
	browser.execute(`app.Reset()`);
}

function Update(data) {
	browser.execute(`app.SetTradeData(${data})`);
}

function TryUpdate(type, index, isReady, surcharge) {
	mp.events.callRemote("server.exChange.changeData", Number(type), Number(index), isReady, Number(surcharge));
}

function Success() {
	mp.events.callRemote("server.exChange.success");
}

function Cancel() {
	mp.events.callRemote("server.exChange.cancel");
}

mp.events.add({
	"client.exChange.open": Open,
	"client.exChange.close": Close,
	"client.exChange.cancel": Cancel,
	"client.exChange.success": Success,
	"client.exChange.changeData": TryUpdate,
	"client.exChange.update": Update,
});