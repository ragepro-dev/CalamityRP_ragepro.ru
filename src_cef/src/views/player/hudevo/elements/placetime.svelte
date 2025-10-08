<script>
    import { TimeFormat } from 'api/moment'
    import { serverDateTime } from 'store/server'
    import { isInputToggled, isWaterMark, isPlayer, isHelp, isPhone } from 'store/hud'
    import keys from 'store/keys'
    import keysName from 'json/keys.js'
    import { charFractionID, charOrganizationID, charUUID, charWanted, charMoney, charBankMoney } from 'store/chars'
    import { format } from 'api/formatter'
    import CountUp from 'api/countup';
    import { executeClientAsyncToGroup } from "api/rage";
    import { currentPage } from './stores.js'
    import { weatherName, formatTime, getWeatherIdToName } from './data'

        let currentWeather = {}

        executeClientAsyncToGroup("getWeather").then((result) => {
            if (result && typeof result === "string") {
                weatherInfo = JSON.parse(result);

                currentWeather = weatherInfo[0];
            }
        });

    // export let SafeSone;

    let userData = {
        UUID:0,
        targetMoney: 0,
        changeMoney: 0,
        timerIdMoney: 0,
        Money: 0,
        targetBank: 0,
        changeBank: 0,
        timerIdBank: 0,
        Bank: 0,
    };

    import { onMount } from 'svelte';
    onMount(async () => {
        //bar.animate(1.0);

        charMoney.subscribe(value => {
            if (userData.Money !== value) {
                CounterUpdate ("Money", value);
            }
        });
        charBankMoney.subscribe(value => {
            if (userData.Bank !== value) {
                CounterUpdate ("Bank", value);
            }
        });
        charUUID.subscribe(value => {
            if (userData.UUID !== value) {
                CounterUpdate ("UUID", value);
            }
        });
    });

    const CounterUpdate = (args, value) => {
        if (userData["timerId" + args])
            clearTimeout (userData["timerId" + args]);
        userData["change" + args] = userData[args] > value ? (0 - (userData[args] - value)) : (value - userData[args]);
        userData[args] = value;
        userData["timerId" + args] = setTimeout (() => {
            userData["timerId" + args] = 0;
            userData["change" + args] = 0;
            if (!userData["target" + args]) {
                userData["target" + args] = new CountUp("target" + args, value);
                //userData["target" + args].start();
                //userData["target" + args].update(value);
            }
            else
                userData["target" + args].update(value);
        }, !userData["target" + args] ? 0 : 5000)
    }

    let isWorld = true;
    window.hudStore.isWorld = (value) => isWorld = value;

    let food = 100;
    window.hudStore.food = (value) => food = value;

    let drink = 100;
    window.hudStore.drink = (value) => drink = value;

    let direction = "NE";
    window.hudStore.direction = (value) => direction = value;

    let street = "";
    window.hudStore.street = (value) => street = value;

    let area = "";
    window.hudStore.area = (value) => area = value;

    let microphone = 0;
    window.hudStore.microphone = (value) => microphone = value

    let isMute = false;
    window.hudStore.isMute = (value) => {
        isMute = value;
    }
    
    let polygon = 0;
    window.hudStore.polygon = (value) => polygon = value;

    let radio = 0;
    window.hudStore.radio = (value) => radio = value;

    
    let serverPlayerId = 0;
    window.serverStore.serverPlayerId = (value) => serverPlayerId = value;

    let serverOnline = 0;
    window.serverStore.serverOnline = (value) => serverOnline = value;

    let greenZone = false;
    window.hudStore.greenZone = (value) => greenZone = value;

    let weatherInfo = []
</script>
   <div>
</div>
    <div class="hud_micro">
        <div class="micro">
            <div class="microbg {microphone ? 'act' : 'none'}">
                <svg width="42" height="42" viewBox="0 0 42 42" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <rect x="-2" y="20.6275" width="32" height="32" rx="5" transform="rotate(-45 -2 20.6275)"></rect>
                </svg>
                <div class="microico">
                    <svg width="10" height="16" viewBox="0 0 20 32" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M19.2739 17.3929C19.2739 16.8182 18.808 16.3523 18.2333 16.3523C17.6586 16.3523 17.1927 16.8182 17.1927 17.3929C17.1927 21.5591 13.8032 24.9487 9.63695 24.9487C5.47071 24.9487 2.08117 21.5591 2.08117 17.3929C2.08117 16.8182 1.61527 16.3523 1.04059 16.3523C0.465906 16.3523 0 16.8182 0 17.3929C0 22.3551 3.77026 26.4521 8.59636 26.9728V29.9186H6.03388C5.4592 29.9186 4.99329 30.3845 4.99329 30.9592C4.99329 31.5339 5.4592 31.9998 6.03388 31.9998H13.2402C13.8148 31.9998 14.2807 31.5339 14.2807 30.9592C14.2807 30.3845 13.8148 29.9186 13.2402 29.9186H10.6777V26.9728C15.5036 26.4521 19.2739 22.3551 19.2739 17.3929Z" fill="url(#paint0_linear_0_1)"/>
                        <path d="M9.63596 23.7409C12.8837 23.7409 15.5258 21.0988 15.5258 17.8511V5.88986C15.5258 2.64212 12.8837 0 9.63596 0C6.38821 0 3.74609 2.64212 3.74609 5.88986V17.8511C3.74609 21.0988 6.38821 23.7409 9.63596 23.7409ZM5.82727 5.88986C5.82727 3.78968 7.53577 2.08117 9.63596 2.08117C11.7361 2.08117 13.4446 3.78968 13.4446 5.88986V17.8511C13.4446 19.9512 11.7361 21.6598 9.63596 21.6598C7.53577 21.6598 5.82727 19.9512 5.82727 17.8511V5.88986Z" fill="url(#paint1_linear_0_1)"/>
                        <defs>
                        <linearGradient id="paint0_linear_0_1" x1="0" y1="24.1761" x2="17.5623" y2="24.1761" gradientUnits="userSpaceOnUse">
                        <stop stop-color="white"/>
                        <stop offset="0.322917" stop-color="white"/>
                        <stop offset="1" stop-color="white"/>
                        </linearGradient>
                        <linearGradient id="paint1_linear_0_1" x1="3.74609" y1="11.8705" x2="14.4798" y2="11.8705" gradientUnits="userSpaceOnUse">
                        <stop stop-color="white"/>
                        <stop offset="0.322917" stop-color="white"/>
                        <stop offset="1" stop-color="white"/>
                        </linearGradient>
                        </defs>
                        </svg>
                </div>
            </div>
        </div>
</div>
{#if greenZone}
<div class="greenzone">
    <p><svg width="11" height="14" viewBox="0 0 11 14" fill="none" xmlns="http://www.w3.org/2000/svg">
        <path d="M0.972578 3.52826L2.88801 2.64543V1.61549L5.46933 0.962008L8.09321 1.61673V2.64165L10.0272 3.56074C10.0835 4.06288 10.1652 5.32257 9.82144 6.84212C9.77255 7.05827 10.8074 6.82675 10.7445 7.03875C10.7445 6.49205 10.7433 3.0899 10.0272 3.56074C9.32313 3.00083 8.94262 1.45955 8.09321 1.61673C6.9721 0.171709 5.53131 0.272256 3.85261 0.874536C3.75107 -0.143645 0.915004 3.89218 0.972621 3.52826H0.972578ZM10.8593 3.14958L10.816 2.91017L8.97297 2.03431V0.874536L5.46788 0L2.00824 0.875766V2.03053L0.21276 2.85814L0.159595 3.08124C0.143628 3.1483 -0.22665 4.74876 0.218411 6.88294C0.479103 8.13306 0.966671 9.3106 1.66776 10.3828C2.53802 11.7138 3.73973 12.8824 5.23955 13.8562L5.46103 14L5.6864 13.8633C7.14243 12.9802 8.32158 11.8688 9.19128 10.5602C9.88946 9.5096 10.4569 8.30978 10.7445 7.03875C11.2338 4.87564 10.8721 3.21996 10.8593 3.14958Z" fill="#28C228"/>
        </svg>
        Безопасно</p>
        </div>
{/if} 
    <div class="data_info">
        <p> {TimeFormat ($serverDateTime, "H:mm")}
            <b>{TimeFormat ($serverDateTime, "DD.MM.YYYY")}</b>
        </p>
    </div>
    <div class="time">
        {TimeFormat ($serverDateTime, "dddd")}
        </div>
    <div class="gps_info">         
        <div class="gps_left">
            <h1>{street}</h1>
            <p>{area}</p>
        </div>
    </div>
    <div class="money">
        <div class="nalmoney" class:hudevo__playerinfo_hide={userData["changeMoney"] !== 0}>
            <svg width="18" height="18" viewBox="0 0 18 18" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path fill-rule="evenodd" clip-rule="evenodd" d="M17.1562 6.75C17.1562 6.52622 17.0674 6.31161 16.9091 6.15338C16.7509 5.99514 16.5363 5.90625 16.3125 5.90625H1.6875C1.46372 5.90625 1.24911 5.99514 1.09088 6.15338C0.932645 6.31161 0.84375 6.52622 0.84375 6.75V14.0625C0.84375 14.2863 0.932645 14.5009 1.09088 14.6591C1.24911 14.8174 1.46372 14.9062 1.6875 14.9062H16.3125C16.5363 14.9062 16.7509 14.8174 16.9091 14.6591C17.0674 14.5009 17.1562 14.2863 17.1562 14.0625V6.75ZM1.96875 12.375C1.96875 12.4496 1.99838 12.5211 2.05113 12.5739C2.10387 12.6266 2.17541 12.6562 2.25 12.6562C2.47378 12.6562 2.68839 12.7451 2.84662 12.9034C3.00486 13.0616 3.09375 13.2762 3.09375 13.5C3.09375 13.5746 3.12338 13.6461 3.17613 13.6989C3.22887 13.7516 3.30041 13.7812 3.375 13.7812H14.625C14.6996 13.7812 14.7711 13.7516 14.8239 13.6989C14.8766 13.6461 14.9062 13.5746 14.9062 13.5C14.9062 13.2762 14.9951 13.0616 15.1534 12.9034C15.3116 12.7451 15.5262 12.6562 15.75 12.6562C15.8246 12.6562 15.8961 12.6266 15.9489 12.5739C16.0016 12.5211 16.0312 12.4496 16.0312 12.375V8.4375C16.0312 8.36291 16.0016 8.29137 15.9489 8.23863C15.8961 8.18588 15.8246 8.15625 15.75 8.15625C15.5262 8.15625 15.3116 8.06736 15.1534 7.90912C14.9951 7.75089 14.9062 7.53628 14.9062 7.3125C14.9063 7.23791 14.8766 7.16637 14.8239 7.11363C14.7711 7.06088 14.6996 7.03125 14.625 7.03125H3.375C3.30041 7.03125 3.22887 7.06088 3.17613 7.11363C3.12338 7.16637 3.09375 7.23791 3.09375 7.3125C3.09375 7.53628 3.00486 7.75089 2.84662 7.90912C2.68839 8.06736 2.47378 8.15625 2.25 8.15625C2.17541 8.15625 2.10387 8.18588 2.05113 8.23863C1.99838 8.29137 1.96875 8.36291 1.96875 8.4375V12.375Z" fill="white"/>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M2.53125 12.1219V8.69062C2.80139 8.63527 3.04934 8.50182 3.24433 8.30683C3.43932 8.11184 3.57277 7.86389 3.62812 7.59375H14.3719C14.4272 7.86389 14.5607 8.11184 14.7557 8.30683C14.9507 8.50182 15.1986 8.63527 15.4688 8.69062V12.1219C15.1986 12.1772 14.9507 12.3107 14.7557 12.5057C14.5607 12.7007 14.4272 12.9486 14.3719 13.2188H3.62812C3.57277 12.9486 3.43932 12.7007 3.24433 12.5057C3.04934 12.3107 2.80139 12.1772 2.53125 12.1219ZM9.00056 8.15484C8.40374 8.15522 7.83148 8.39249 7.40949 8.81453C6.9875 9.23657 6.7503 9.80887 6.75 10.4057C6.7503 11.0025 6.98751 11.5747 7.4095 11.9967C7.8315 12.4187 8.40377 12.656 9.00056 12.6562C9.59738 12.656 10.1697 12.4188 10.5917 11.9968C11.0138 11.5748 11.251 11.0025 11.2514 10.4057C11.2511 9.80882 11.0139 9.23648 10.5918 8.81443C10.1698 8.39238 9.59743 8.15514 9.00056 8.15484Z" fill="white"/>
                <path d="M9.00056 12.0937C9.93285 12.0937 10.6886 11.338 10.6886 10.4057C10.6886 9.47339 9.93285 8.71762 9.00056 8.71762C8.06827 8.71762 7.3125 9.47339 7.3125 10.4057C7.3125 11.338 8.06827 12.0937 9.00056 12.0937Z" fill="white"/>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M6.05333 5.34374L13.2064 3.42703C13.242 3.41734 13.2793 3.4148 13.316 3.41957C13.3526 3.42433 13.388 3.4363 13.42 3.45478C13.452 3.47326 13.4801 3.49789 13.5025 3.52725C13.525 3.55661 13.5414 3.59013 13.5509 3.62587C13.5796 3.73291 13.629 3.83325 13.6965 3.92117C13.7639 4.00909 13.848 4.08287 13.9439 4.13829C14.0399 4.19371 14.1458 4.22969 14.2557 4.24417C14.3655 4.25865 14.4772 4.25135 14.5842 4.22268C14.6563 4.20351 14.733 4.21367 14.7975 4.25094C14.8621 4.28821 14.9093 4.34955 14.9287 4.42152L15.176 5.34374H16.261L15.5244 2.59424C15.4957 2.4872 15.4462 2.38686 15.3788 2.29895C15.3113 2.21103 15.2272 2.13727 15.1312 2.08188C15.0352 2.02648 14.9293 1.99054 14.8194 1.9761C14.7095 1.96166 14.5979 1.969 14.4908 1.99771L2.00305 5.34374H6.05333Z" fill="white"/>
                <path fill-rule="evenodd" clip-rule="evenodd" d="M8.22656 5.34373L13.1077 4.03592C13.2309 4.28256 13.424 4.48755 13.6628 4.62541C13.9016 4.76326 14.1757 4.82791 14.4509 4.81133L14.5935 5.34373H8.22656Z" fill="white"/>
            </svg>                 
            <b>$<p id="targetMoney">0</p></b>       
            {#if userData["changeMoney"] !== 0}
                <p class="moneypush" style={`color:${userData["changeMoney"] > 0 ? "#0A4BFF" : "#00BBFF"}`}>{userData["changeMoney"] > 0 ? "+" : "-"}{format("money", userData["changeMoney"])}</p>
            {/if}
        </div>
        <div class="bankmoney" class:hudevo__playerinfo_hide={userData["changeBank"] !== 0}>
            <svg width="23" height="20" viewBox="0 0 23 20" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path d="M19.1018 0L9.8125 3.06H20.2748L19.1018 0Z" fill="white"/>
                <path d="M15.065 8.98593H23V6.04094C22.9865 5.57444 22.7735 5.13188 22.4076 4.8102C22.0417 4.48852 21.5527 4.31394 21.0477 4.32469H1.95229C1.44733 4.31394 0.958338 4.48852 0.592416 4.8102C0.226493 5.13188 0.0134689 5.57444 0 6.04094L0 18.2909C0.0134689 18.7574 0.226493 19.2 0.592416 19.5217C0.958338 19.8433 1.44733 20.0179 1.95229 20.0072H21.0477C21.5536 20.0179 22.0434 19.8427 22.4095 19.5199C22.7755 19.1972 22.9879 18.7533 23 18.2859V14.1397H15.065C14.56 14.1504 14.071 13.9758 13.7051 13.6542C13.3392 13.3325 13.1262 12.8899 13.1127 12.4234V10.6997C13.1269 10.2336 13.3402 9.79172 13.7061 9.47057C14.0719 9.14943 14.5605 8.97517 15.065 8.98593Z" fill="white"/>
                <path d="M15.0481 10.0098C14.8924 10.0098 14.743 10.0669 14.6329 10.1687C14.5228 10.2704 14.4609 10.4084 14.4609 10.5523V12.3635C14.4609 12.5074 14.5228 12.6454 14.6329 12.7471C14.743 12.8489 14.8924 12.906 15.0481 12.906H22.9993V10.0098H15.0481ZM16.0371 12.2935C15.8581 12.2935 15.6831 12.2445 15.5342 12.1526C15.3854 12.0607 15.2694 11.9301 15.2009 11.7773C15.1324 11.6245 15.1145 11.4564 15.1494 11.2941C15.1843 11.1319 15.2705 10.9829 15.3971 10.866C15.5237 10.749 15.685 10.6694 15.8605 10.6371C16.0361 10.6048 16.2181 10.6214 16.3835 10.6847C16.5488 10.748 16.6902 10.8552 16.7897 10.9927C16.8891 11.1302 16.9422 11.2919 16.9422 11.4573C16.9422 11.6789 16.847 11.8914 16.6776 12.0481C16.5081 12.2049 16.2783 12.2932 16.0384 12.2935H16.0371Z" fill="white"/>
                </svg>                                 
            <b>$<p id="targetBank">0</p></b>           
            {#if userData["changeBank"] !== 0}
                <p class="moneypush" style={`color:${userData["changeBank"] > 0 ? "#0A4BFF" : "#00BBFF"}`}>{userData["changeBank"] > 0 ? "+" : "-"}{format("money", userData["changeBank"])}</p>
            {/if}
        </div>
    </div>

<!-- <div class="hudevo__placetime">
    {#if isWorld}
    <div class="hudevo__placetime_image">
        <div class="hudevo__placetime_cirlce">{direction}</div>
        <div class="hudevo__placetime_title">{street}</div>
        <div class="hudevo__placetime_subtitle">{area}</div>
    </div>
    {/if}
    {#if $isPlayer}
    <div class="hudevo__placetime_image">
        <div class="hudevo__placetime_cirlce"><div class="hudevoicon-clock"></div></div>
        <div class="hudevo__placetime_title">{TimeFormat ($serverDateTime, "H:mm")}</div>
        <div class="hudevo__placetime_subtitle">{TimeFormat ($serverDateTime, "DD.MM.YYYY")}</div>
    </div>
    {/if}
    <div class="placetime__buttons">
        <div class="playerinfo__box">
            <CustomKey bottom={true} keyCode={$keys[36]} nonactive={isMute || $isInputToggled}>
                <span class="{micIcon} placetime__icon" class:active={microphone} class:polygon={polygon} class:mute={isMute} />
                <div class="playerinfo__box_key">{keysName[$keys[36]]}</div>
            </CustomKey>
        </div>
        {#if $charFractionID > 0 || $charOrganizationID > 0}
            <div class="playerinfo__box">
                <CustomKey bottom={true} keyCode={$keys[50]} nonactive={isMute || $isInputToggled}>
                    <span class="hudevoicon-radio placetime__icon" class:active={radio} class:polygon={polygon} class:mute={isMute} />
                    <div class="playerinfo__box_key">{keysName[$keys[50]]}</div>
                </CustomKey>
            </div>
        {/if}
        {#if $isHelp}
            <div class="playerinfo__box">
                <CustomKey bottom={true} keyCode={$keys[30]} nonactive={isMute || $isInputToggled}>
                    <span class="hud__icon-phone placetime__icon" class:active={$isPhone} />
                    <div class="playerinfo__box_key">{keysName[$keys[30]]}</div>
                </CustomKey>
            </div>
            <div class="playerinfo__box">
                <CustomKey bottom={true} keyCode={$keys[12]} nonactive={isMute || $isInputToggled}>
                    <span class="hud__icon-inventory placetime__icon"></span>
                    <div class="playerinfo__box_key">{keysName[$keys[12]]}</div>
                </CustomKey>
            </div>
            <div class="playerinfo__box">
                <CustomKey bottom={true} keyCode={$keys[21]} nonactive={isMute || $isInputToggled} keyDonate={true}>
                    <span class="hud__icon-money placetime__icon"></span>
                    <div class="playerinfo__box_key">{keysName[$keys[21]]}</div>
                </CustomKey>
            </div>
        {/if}
    </div>
    {#if greenZone}
        <div class="hudevo__greenzone" style="margin-bottom: -{SafeSone.y}px">
            <div class="hudevoicon-shield"></div>
            <div class="hudevo__greenzone_text"><b>Зеленая</b> зона</div>
        </div>
    {/if}
</div> -->