import { createApp, ref, computed } from 'vue';

const carmarket = {
    setup() {
        const Opened = ref(true);

        const carmodel = ref("gemera");
        const carmarketmodel = ref("Koenigsegg Gemera");
        const carmarketseller = ref("Ale_Admin");
        const carmarketprice = ref(13500000);
        const carmarketspec1 = ref(3);
        const carmarketspec2 = ref(2);
        const carmarketspec3 = ref(0);
        const carmarketspec4 = ref(2);
        const carmarketspec5 = ref(1);
        const carmarketdef1 = ref(10000000);
        const carmarketdef2 = ref(364);
        const confirmbuy = ref(0);

        const formattedPrice = computed(() => {
            return carmarketprice.value.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ' ');
        });

        const formattedSeller = computed(() => {
            return carmarketseller.value.replace(/_/g, ' ');
        });

        const formattedGosPrice = computed(() => {
            return carmarketdef1.value.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ' ');
        });

        const buyCar = () => {
            if (confirmbuy.value) {
                mp.trigger("buy:carmarket::client");
            } else {
                mp.trigger('notify', 1, 9, translateText("Вы не подтвердили действие."), 3000);
            }
        };

        const Open = () => {
            Opened.value = true;
        };

        const Close = () => {
            mp.trigger("close:carmarket::client");
            Opened.value = false;
        };

        const getImageUrl = () => {
            if (carmodel.value === "") return;
            return `https://cdn.majestic-files.com/img/vehicles/${carmodel.value}.png`;
        };

        return {
            Opened,
            carmodel,
            carmarketmodel,
            carmarketseller,
            carmarketprice,
            carmarketspec1,
            carmarketspec2,
            carmarketspec3,
            carmarketspec4,
            carmarketspec5,
            carmarketdef1,
            carmarketdef2,
            confirmbuy,
            formattedPrice,
            formattedSeller,
            formattedGosPrice,
            buyCar,
            Open,
            Close,
            getImageUrl,
        };
    }
};

createApp(carmarket).mount('#carmarket');
