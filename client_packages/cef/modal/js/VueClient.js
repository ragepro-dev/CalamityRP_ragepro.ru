var app = new Vue({
    el: "#app",
    data: {
	Opened: false,

		message: "",
    },
    methods: {
        Open() {
            this.Opened = true;
        },
        Close() {
            this.Opened = false;
        },
        Button1() {
            mp.trigger('client:OnDialogCallback', true);
        },
        Button2() {
            mp.trigger('client:OnDialogCallback', false);
        },
    }
});