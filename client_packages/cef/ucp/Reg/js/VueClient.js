var app = new Vue({
    el: "#app",
    data: {
	Opened: false,

    username: '',
    email: '',
    pass1: '',
    pass2: '',
    promo: ''
    },
    methods: {
        Open() {
            this.Opened = true;
        },
        Close() {
            this.Opened = false;
        },
        ButtonSuccessReg() {
            mp.events.call("client:OnSignUpv2", this.username, this.email, this.promo, this.pass1, this.pass2);
        },
        ButtonCancel() {
            mp.events.call('client:RegClose');
            mp.events.call('client:AuthOpen');
        },
    }
});