var app = new Vue({
    el: "#app",
    data: {
       Opened: false,

        	eat: "",
		water: "",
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