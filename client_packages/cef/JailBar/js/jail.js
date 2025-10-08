var jail = new Vue({
    el: "#jail",
    data: {
        Opened: true,

		jailadmin: "",
		jailtime: "",
		jailreason: "",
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