var app = new Vue({
    el: "#app",
    data: {
       Opened: false,

		hp: 0,
		ar: 0,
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