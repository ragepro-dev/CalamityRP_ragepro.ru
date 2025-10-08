var app = new Vue({
    el: "#app",
    data: {
	Opened: false,

    login: '',
    },
    methods: {
        Open() {
            this.Opened = true;
        },
        Close() {
            this.Opened = false;
        },
        ButtonSendCode() {
            mp.events.call('restorepass', 0, this.login);
        },
        ButtonCancel() {
            mp.events.call('client:RestoreClose');
            mp.events.call('client:AuthOpen');
        },
    }
});