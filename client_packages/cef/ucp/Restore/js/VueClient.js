var app = new Vue({
    el: "#app",
    data: {
	Opened: false,

    code: '',
    },
    methods: {
        Open() {
            this.Opened = true;
        },
        Close() {
            this.Opened = false;
        },
        ButtonSendCode() {
            mp.events.call('restorepass', 1, this.code);
        },
        ButtonCancel() {
            mp.events.call('client:CodeConfirmClose');
            mp.events.call('client:RestoreOpen');
        },
    }
});