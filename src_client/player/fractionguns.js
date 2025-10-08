gm.events.add('policeg', () => {
    let data = [
        translateText("Дубинка"),
        translateText("Пистолет"),
        "SMG",
        translateText("Дробовик"),
        "Tazer",
        translateText("Бронежилет"),
        translateText("Аптечка"),
        translateText("9mm x12"),
        translateText("5.56mm x30"),
        translateText("12mm x6"),
        translateText("Сдать бронежилет")
    ];
    global.openSM(4, JSON.stringify(data));
});

gm.events.add('fbiguns', () => {
    let data = [
        "Tazer",
        translateText("Пистолет"),
        translateText("ПОС"),
        translateText("Карабин"),
        translateText("Снайперская винтовка"),
        translateText("Бронежилет"),
        translateText("Аптечка"),
        translateText("9mm x12"),
        translateText("5.56mm x30"),
        translateText("7.62mm x30"),
        translateText(".50mm x5"),
        "Бейдж",
        translateText("Сдать бронежилет")
    ];
    global.openSM(3, JSON.stringify(data));
});

gm.events.add('govguns', () => {
    let data = [
        "Tazer",
        translateText("Пистолет"),
        "Advanced Rifle",
        "Gusenberg Sweeper",
        translateText("Бронежилет"),
        translateText("Аптечка"),
        translateText("9mm x12"),
        translateText("5.56mm x30"),
        translateText("7.62mm x30"),
        translateText("Сдать бронежилет")
    ];
    global.openSM(6, JSON.stringify(data));
});

gm.events.add('armyguns', () => {
    let data = [
        translateText("Пистолет"),
        translateText("Карабин"),
		translateText("Боевой пулемет"),
        translateText("Бронежилет"),
        translateText("Аптечка"),
        translateText("9mm x12"),
        translateText("7.62mm x30"),
		translateText("5.56mm x100"),
        translateText("Сдать бронежилет")
    ];
    global.openSM(7, JSON.stringify(data));
});