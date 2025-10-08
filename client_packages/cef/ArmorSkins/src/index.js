var app = new Vue({
    el: "#app",
    data: {
        Opened: !true,
        categories: ["ArmorsSkins"],
        selectedCategoryId: "ArmorsSkins",
        selectedProductIndex: -1,
        products: {
            "ArmorsSkins": [
                { ItemId: 0, Name: "Стандартный" },
                { ItemId: 1, Name: "Скин №1" },
                { ItemId: 2, Name: "Скин №2" },
                { ItemId: 3, Name: "Скин №3" },
                { ItemId: 4, Name: "Скин №4" },
                { ItemId: 5, Name: "Скин №5" },
                { ItemId: 6, Name: "Скин №6" },
                { ItemId: 7, Name: "Скин №7" },
                { ItemId: 8, Name: "Скин №8" },
                { ItemId: 9, Name: "Скин №9" },
                { ItemId: 10, Name: "Скин №10" },
                { ItemId: 11, Name: "Скин №11" },
                { ItemId: 12, Name: "Скин №12" },
                { ItemId: 13, Name: "Скин №13" },
                { ItemId: 14, Name: "Скин №14" },
                { ItemId: 15, Name: "Скин №15" },
                { ItemId: 16, Name: "Скин №16" },
                { ItemId: 17, Name: "Скин №17" },
                { ItemId: 18, Name: "Скин №18" },
                { ItemId: 19, Name: "Скин №19" },
            ]
        }
    },
    methods: {
        Open() {
            this.selectedProductIndex = -1;

            this.Opened = true;
            this.$forceUpdate();
        },

        TryClose() {
            this.CallClient("client.skins.close");
        },

        Reset() {
            this.Opened = false;
        },

        KeyUp(event) {
            if (!this.Opened) return;
            switch(event.keyCode) {
                case 27:
                    this.TryClose();
                    return;
            }
        },

        CallClient(eventName, ...args) {
            try {
                mp.trigger(eventName, ...args);
            }
            catch { console.log(`Использован - Скин №${args}.`) }
        },
        selectCategory(cateogry) {
            this.selectedCategoryId = cateogry;
        },
        OnAction(index) {
            this.CallClient("client.skins.action", index);
        },
    }
});

document.addEventListener('keyup', app.KeyUp);