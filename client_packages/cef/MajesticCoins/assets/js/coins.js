var app = new Vue({
    el: "#app",
    data: {
	Opened: false,

        	coins: "500",
        	time: "04:59",
		received: 0,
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