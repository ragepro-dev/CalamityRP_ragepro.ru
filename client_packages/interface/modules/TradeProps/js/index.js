var app = new Vue({
    el: ".tradeprops",
    data: {
        active: false,

        PropsNames: ["Выберите имущество", "Транспорт", "Дом", "Бизнес"],
        isShowCategories: false,
        selectedType: 0,
        selectedData: 0,
        isReady: false,
        isOwner: true,
        Surcharge: '',

        data: {
            Vehicles: [{ Model: "gt63s", Name: "Mercedes-Benz AMG GT63", Number: "777", Mile: 2000, Tun: { Engine: 2, Turbo: 1, Suspension: 0, Transmission: 1 } }, { Name: "Test test", Number: "777", Mile: 2000, Tun: { Engine: 2, Turbo: 1, Suspension: 0, Transmission: 1 } }],
            Businesses: [{ Name: "Заправочная станция", Id: 1, Type: 0, Price: 40000 }],
            Houses: [{ Name: "Дом", Id: 2, Price: 400000, Garage: 4, Type: "Элитный" }],
        },

        trade: window.mp ? { Type: 0, PlayerName: "" } : {
            PlayerName: "",
            Ready: false,
            Type: 1,
            Data: { Model: "g63", Name: "Mercedes-Benz AMG GT63", Number: "777", Mile: 2000, Tun: { Engine: 2, Turbo: 1, Suspension: 0, Transmission: 1 } },
            Surcharge: 0,
        },

        svg: {
            'arrow-switch': `
                <svg data-v-f3fc0524="" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 7.121 12.121"><path data-v-f3fc0524="" d="M-512.534,4734l-5,5,5,5" transform="translate(518.595 -4732.939)" fill="none" stroke="#f9f9f9" stroke-linecap="round" stroke-width="1.5"></path></svg>
            `,
        }
    },
    methods: {
        Open(name, isOwner, data) {
            this.trade.PlayerName = name;
            this.trade.Type = 0;
			this.trade.Ready = false;
			
            this.isOwner = isOwner;
            this.data = data;

            this.active = true;
        },
        Reset() {
            this.active = false;

            this.Surcharge = '';
            this.isShowCategories = false;
            this.selectedData = 0;
            this.selectedType = 0;
            this.isReady = false;
            this.isOwner = false;

            this.trade.Ready = false;
            this.trade.Type = 0;
        },
        SelectType(type) {
            var newArray = this.GetDataFromType(type);
            if (newArray == null || newArray.length == 0) {
				mp.trigger("notify", 1, 9, `У вас нет имущества: ${this.PropsNames[type]}`, 3000);
                return;
            }

            this.selectedType = type;
            this.selectedData = 0;
            this.isShowCategories = false;
            this.UpdateExchangeData();
        },
        PlayerReady(toggle) {
            this.isReady = toggle;
            this.UpdateExchangeData();
        },
        FlippingData(type) {
            var array = this.GetDataFromType();
            if (array == null) return;

            switch(type) {
                case "right":
                    if (this.selectedData >= array.length - 1) return;
                    this.selectedData++;
                    break;
                case "left":
                    if (this.selectedData <= 0) return;
                    this.selectedData--;
                    break;
            }
        },
        GetDataFromType(type = -1) {
            if (type == -1)
                type = this.selectedType;

            switch(type) {
                case 1: 
                    return this.data.Vehicles;
                case 2: 
                    return this.data.Houses;
                case 3: 
                    return this.data.Businesses;
                default: return null;
            }
        },

        Cancel() {
            mp.trigger("client.exChange.cancel");
        },
        Succes() {
            mp.trigger("client.exChange.success");
        },

        UpdateExchangeData() {
            mp.trigger("client.exChange.changeData", this.selectedType, this.selectedData, this.isReady, this.Surcharge);
        },


        SetTradeData(data) {
            this.trade = data;
        },


        getPicture(type, item) {
            switch(type) {
                case "vehicle":
                    return `https://cdn.majestic-files.com/img/vehicles/${item.Model}.png`;
                case "houseExterior":
                    return `https://cdn.majestic-files.com/img/property/houses/exteriors/1.jpg`
                case "houseInterior":
                    return `https://cdn.majestic-files.com/img/property/houses/interiors/${item.Id + 1}.png`
                case "business":
                    return `https://cdn.majestic-files.com/img/playermenu/property/clothes_shops/2.jpg`;
                default:
                    return "";
            }
        },
    }
});