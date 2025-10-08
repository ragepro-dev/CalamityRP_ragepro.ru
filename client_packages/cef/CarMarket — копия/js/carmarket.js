var carmarket = new Vue({
    el: "#carmarket",
    data: {
        Opened: true,

		carmarketmodel: "Aston Martin DB11",
		carmarketseller: "Ale Admin",
		carmarketprice: 5100000,
		carmarketspec1: 6500000,
		carmarketspec2: 314,
		carmarketspec3: 2,
		carmarketspec4: 5.4,
    },
    methods: {
        Open() {
            this.Opened = true;
        },
        Close() {
            this.Opened = false;
        },
    }
});