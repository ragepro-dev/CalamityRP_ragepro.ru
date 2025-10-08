var app = new Vue({
    el: "#app",
    data: {
        Opened: true,

		login: "",
		static: null,
		admin: "",
		start: "",
		end: "",
		reason: ""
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