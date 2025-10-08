var AutoSchool = new Vue({
    el: ".autoschool",
    data: {
        active: false,
        answers: [null],

        page: 0,
        timer: null,
    },
    methods: {
        Open: function() {
            this.active = true;
            this.page = 0;
        },
        buyTest: function() {
	    mp.trigger('events.__callRemote', 'server:teoria_autoschool:buytest');
        },
        setAnswer: function(type, id) {
            this.answers[type] = id;
            this.$forceUpdate();
        },
	CheckRules: function() {
	    this.page = 2;
	},
	MainPage: function() {
	    this.page = 0;
	},
        doneTest: function() {
            let complete = 0;
            if (this.answers[0] == 1)
                complete += 1;

            if (this.answers[1] == 0)
                complete += 1;

            if (this.answers[2] == 0)
                complete += 1;

            if (this.answers[3] == 1)
                complete += 1;

            if (this.answers[4] == 1)
                complete += 1;

            if (this.answers[5] == 2)
                complete += 1;

            if (this.answers[6] == 0)
                complete += 1;

            if (this.answers[7] == 1)
                complete += 1;

            if (this.answers[8] == 3)
                complete += 1;

            console.log(`${complete}`);
            if (complete <= 6) mp.trigger('events.__callRemote', 'server:teoria_autoschool:result', 0);
            else mp.trigger('events.__callRemote', 'server:teoria_autoschool:result', 1);
        },
        Close: function() {
            mp.trigger("client:teoria_autoschool:close");
        },
    }
});