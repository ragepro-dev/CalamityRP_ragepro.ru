var prison = new Vue({
    el: "#prison",
    data: {
        Opened: true,

		prisonplayer: "",
		prisontime: "",
		prisonreason: "",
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