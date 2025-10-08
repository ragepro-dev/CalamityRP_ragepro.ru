var app = new Vue({
    el: "#app",
    data: {
	Opened: false,

    username: '',
    password: ''
    },
    methods: {
        Open() {
            this.Opened = true;
        },
        Close() {
            this.Opened = false;
        },
        ButtonEnter() {
            mp.events.call('client:OnSignInv2', this.username, this.password);
        },
        ButtonReg() {
            mp.events.call('client:AuthClose');
            mp.events.call('client:RegOpen');
        },
	    ButtonRestore() {
	        mp.events.call('client:AuthClose');
            mp.events.call('client:RestoreOpen');
	    },
    }
});