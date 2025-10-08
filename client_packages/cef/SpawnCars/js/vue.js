var App = new Vue({
    el: "#app",
    data: {
        Opened: true,

        vehicles: [
            {
		vehName: "Gemera",
		vehNumber: "Calamity",
		vehSlots: "5"
            }
        ],
    },
    methods: {
        Open() {
            this.Opened = true;
        },
        Close() {
            this.Opened = false;
        },
	open(data, slots) {
            this.vehicles = data;
            this.Opened = true;
        },
	spawnCar(vehName) {
	    console.log(vehName);
	},
	onTake(number) {
            mp.trigger("client.parkingPlace.take", number);
        }
    }
});