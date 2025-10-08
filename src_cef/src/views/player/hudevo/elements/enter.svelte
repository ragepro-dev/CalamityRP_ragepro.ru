<script>
    import { translateText } from 'lang'
    import { fly } from 'svelte/transition';
    import keys from 'store/keys'
    import keysName from 'json/keys.js'

    const InfoData = {
        Warehouse: translateText('player2', 'Открыть склад'),
        DriveSchool: translateText('player2', 'Открыть меню автошколы'),
        RentCar: translateText('player2', 'Открыть меню аренды'),
        Festive: translateText('player2', 'Открыть обмен Coin'),
        SaluteShop: translateText('player2', 'Открыть магазин фейерверков'),
        BlackMarket: translateText('player2', 'Открыть чёрный рынок'),
        TankRoyale: translateText('player2', 'Регистрация Tank Royale'),
        Casino: translateText('player2', 'двери в казино'),
        Atm: translateText('player2', 'Открыть меню банкомата'),
        Electrician: translateText('player2', 'Переодеться'),
        Repair: translateText('player2', 'Ремонтировать транспорт'),
        SeatingArrangements: translateText('player2', 'Взаимодействовать'),
        BuyPoints: translateText('player2', 'Купить алкоголь'),
        EnterGarage: translateText('player2', 'Войти в гараж'),
        ExitGarage: translateText('player2', 'Выйти из гаража'),
        EnterHouse: [
            {
                text: translateText('player2', 'Войти в дом'),
                key: 9
            },
            {
                text: translateText('player2', 'Открыть/закрыть дом'),
                key: 39
            }
        ],
        ExitHouse: translateText('player2', 'Выйти из дома'),
        HealkitHouse: translateText('player2', 'Использовать аптечку'),
        EnterHotel: translateText('player2', 'Войти в отель'),
        ExitHotel: translateText('player2', 'Выйти из отеля'),
        CarRentHotel: translateText('player2', 'Арендовать скутер'),
        FractionCityhallBeginWorkDay: translateText('player2', 'Раздевалка CityHall'),
        FractionCityhallGunMenu: translateText('player2', 'Оружейный склад CityHall'),
        JobGoPosta: translateText('player2', 'Начать работу почтальона'),
        JobGoPostaCar: translateText('player2', 'Взять рабочий транспорт'),
        TakeMoney: translateText('player2', 'Взять мешок с деньгами'),
        ChangeAutoNumber: translateText('player2', 'Открыть меню смены номеров'),
        ElectionPoint: translateText('player2', 'Открыть меню выборов'),
        Bear: translateText('player2', 'Нажмите чтобы поднять мишку'),

        BoatFix: translateText('player2', 'Нажмите чтобы починить лодку'),

        buyMetro: translateText('player2', 'Купить билет'),
        exitMetro: translateText('player2', 'Для выхода'),
        Seating: translateText('player2', 'Чтобы сесть'),
        SeatingUp: translateText('player2', 'Встать'),
    }

    let visible = false;
    window.hudEnter = (text) => {
        if (text === -1)
            visible = false;
        else
            visible = InfoData[text] ? InfoData[text] : translateText('player2', 'Нажмите для взаимодействия');
    }
</script>
{#if visible}
    {#if typeof visible == "string"}
    <div class="hud_use">
        <div class="usetitle">
            <div class="titleico">
                <svg width="55" height="55" viewBox="0 0 55 55" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <g filter="url(#filter0_d_44_957)">
                    <path d="M26.8805 7.59071C22.9898 7.72658 19.2234 8.99499 16.0431 11.2404C12.8629 13.4858 10.4071 16.6105 8.97693 20.2314C7.54678 23.8522 7.20448 27.8118 7.99201 31.6243C8.77953 35.4369 10.6626 38.9367 13.4104 41.6946C16.1581 44.4525 19.651 46.3485 23.4606 47.15C27.2703 47.9516 31.231 47.6239 34.8571 46.2071C38.4832 44.7903 41.617 42.346 43.8741 39.174C46.1312 36.002 47.4134 32.2403 47.5636 28.3501L45.5651 28.273C45.4299 31.7741 44.2759 35.1597 42.2445 38.0145C40.2131 40.8692 37.3927 43.0691 34.1293 44.3442C30.8658 45.6193 27.3011 45.9143 23.8724 45.1929C20.4437 44.4715 17.3001 42.7651 14.8272 40.283C12.3542 37.8009 10.6594 34.6511 9.95066 31.2197C9.24189 27.7884 9.54996 24.2249 10.8371 20.9661C12.1242 17.7073 14.3344 14.8951 17.1967 12.8742C20.0589 10.8533 23.4487 9.71177 26.9503 9.58949L26.8805 7.59071Z" fill="#0BFFDF"></path>
                    </g>
                    <defs>
                    <filter id="filter0_d_44_957" x="0.578613" y="0.590698" width="53.9849" height="53.9879" filterUnits="userSpaceOnUse" color-interpolation-filters="sRGB">
                    <feFlood flood-opacity="0" result="BackgroundImageFix"></feFlood>
                    <feColorhuy in="SourceAlpha" type="huy" values="0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 127 0" result="hardAlpha"></feColorhuy>
                    <feOffset></feOffset>
                    <feGaussianBlur stdDeviation="3.5"></feGaussianBlur>
                    <feComposite in2="hardAlpha" operator="out"></feComposite>
                    <feColorhuy type="huy" values="0 0 0 0 0.976471 0 0 0 0 0.376471 0 0 0 0 0.117647 0 0 0 0.5 0"></feColorhuy>
                    <feBlend mode="normal" in2="BackgroundImageFix" result="effect1_dropShadow_44_957"></feBlend>
                    <feBlend mode="normal" in="SourceGraphic" in2="effect1_dropShadow_44_957" result="shape"></feBlend>
                    </filter>
                    </defs>
                </svg>
            </div>
            <p>{keysName[$keys[9]]}</p>
        </div>
        <div class="usetext">{visible}</div>
    </div>
    {:else}
        {#each visible as item}   
            <div class="hud_use">
                <div class="usetitle">
                    <div class="titleico">
                        <svg width="55" height="55" viewBox="0 0 55 55" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <g filter="url(#filter0_d_44_957)">
                            <path d="M26.8805 7.59071C22.9898 7.72658 19.2234 8.99499 16.0431 11.2404C12.8629 13.4858 10.4071 16.6105 8.97693 20.2314C7.54678 23.8522 7.20448 27.8118 7.99201 31.6243C8.77953 35.4369 10.6626 38.9367 13.4104 41.6946C16.1581 44.4525 19.651 46.3485 23.4606 47.15C27.2703 47.9516 31.231 47.6239 34.8571 46.2071C38.4832 44.7903 41.617 42.346 43.8741 39.174C46.1312 36.002 47.4134 32.2403 47.5636 28.3501L45.5651 28.273C45.4299 31.7741 44.2759 35.1597 42.2445 38.0145C40.2131 40.8692 37.3927 43.0691 34.1293 44.3442C30.8658 45.6193 27.3011 45.9143 23.8724 45.1929C20.4437 44.4715 17.3001 42.7651 14.8272 40.283C12.3542 37.8009 10.6594 34.6511 9.95066 31.2197C9.24189 27.7884 9.54996 24.2249 10.8371 20.9661C12.1242 17.7073 14.3344 14.8951 17.1967 12.8742C20.0589 10.8533 23.4487 9.71177 26.9503 9.58949L26.8805 7.59071Z" fill="#0BFFDF"></path>
                            </g>
                            <defs>
                            <filter id="filter0_d_44_957" x="0.578613" y="0.590698" width="53.9849" height="53.9879" filterUnits="userSpaceOnUse" color-interpolation-filters="sRGB">
                            <feFlood flood-opacity="0" result="BackgroundImageFix"></feFlood>
                            <feColorhuy in="SourceAlpha" type="huy" values="0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 127 0" result="hardAlpha"></feColorhuy>
                            <feOffset></feOffset>
                            <feGaussianBlur stdDeviation="3.5"></feGaussianBlur>
                            <feComposite in2="hardAlpha" operator="out"></feComposite>
                            <feColorhuy type="huy" values="0 0 0 0 0.976471 0 0 0 0 0.376471 0 0 0 0 0.117647 0 0 0 0.5 0"></feColorhuy>
                            <feBlend mode="normal" in2="BackgroundImageFix" result="effect1_dropShadow_44_957"></feBlend>
                            <feBlend mode="normal" in="SourceGraphic" in2="effect1_dropShadow_44_957" result="shape"></feBlend>
                            </filter>
                            </defs>
                        </svg>
                    </div>
                    <p>{keysName[$keys[item.key]]}</p>
                </div>
                <div class="usetext">{item.text}</div>
            </div>
        {/each} 
    {/if}
{/if}


<!-- {#if visible}
    {#if typeof visible == "string"}
    <div class="box-flex box-center">
        <div class="buttonsinfo__button mr-6">{keysName[$keys[9]]}</div>
        <div class="hudevo-usebutton__text">{visible}</div>
    </div>
    {:else}    
        <div class="box-column box-center hudevo__enters">
            {#each visible as item}            
                <div class="hudevo__enter mb-5">
                    <div class="buttonsinfo__button mr-6">{keysName[$keys[item.key]]}</div>
                    <div class="hudevo-usebutton__text">{item.text}</div>
                </div>
            {/each}
        </div>
    {/if}
{/if} -->