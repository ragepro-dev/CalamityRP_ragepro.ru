<script>
    import { itemsInfo } from 'json/itemsInfo.js'
    import { serverDonatMultiplier } from 'store/server'
    import { charUUID, charWanted, charMoney, charBankMoney } from 'store/chars'
    import { isWaterMark, isPlayer } from 'store/hud'
    import { otherStatsData } from 'store/account'
    import { fly } from 'svelte/transition';
    import { format } from 'api/formatter'
    import CountUp from 'api/countup';

    import './assets/fonts/stylesheet.css'
    import './assets/css/style.css'

    import { translateText } from 'lang'
    import { getQuest } from 'json/quests/quests.js';
    import { storeQuests, selectQuest } from 'store/quest'
    import keys from 'store/keys'
    import keysName from 'json/keys.js'
    import { executeClient } from 'api/rage'
    import { isHelp } from 'store/hud'
    import './assets/css/style.css'

    let QuestsList = [];
    let OldQuest = [];

    let quest = false;
    const onSelectQuest = (actorName) => {

        const listIndex = QuestsList.findIndex(q => q.ActorName == actorName);
        if (QuestsList [listIndex]) {
            quest = QuestsList [listIndex];
            return;
        }
        quest = false;
    }

    storeQuests.subscribe((value) => {
        if (value && value.length && OldQuest != value) {
            executeClient ("client.quest.selectQuest.Clear");

            OldQuest = value;
            QuestsList = [];

            value.forEach(questData => {
                const questInfo = getQuest(questData.ActorName, questData.Line);

                if (questInfo && questInfo.Title && questInfo.Tasks && questInfo.Tasks [questData.Stage]) {
                    executeClient ("client.quest.selectQuest.Add", questData.ActorName, (questInfo.Tasks.length - 1) === questData.Stage);

                    QuestsList.push ({
                        ActorName: questData.ActorName,
                        Title: questInfo.Title,
                        Text: questInfo.Tasks [questData.Stage]
                    });
                }
            });
            QuestsList = QuestsList;

            if (!quest && QuestsList.length && typeof QuestsList [0] === "object" && typeof $selectQuest !== "string") {
                quest = QuestsList [0];
                selectQuest.set (quest.ActorName);
                return;
            }

            onSelectQuest ($selectQuest);
        }
    });

    selectQuest.subscribe((value) => {
        onSelectQuest (value);
    });
    
    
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

    let serverName = "";
    window.setServerName = (name) => serverName = name;

    let isRotate = false;
    
    const secretFunction = () => {
        isRotate = !isRotate;

    }

    let serverPlayerId = 0;
    window.serverStore.serverPlayerId = (value) => serverPlayerId = value;

    let serverOnline = 0; 
    window.serverStore.serverOnline = (value) => serverOnline = value;

    let weaponItemId = 0;
    window.hudStore.weaponItemId = (value) => weaponItemId = value;

    let clipSize = 0;
    window.hudStore.clipSize = (value) => clipSize = value;

    let ammo = 0;
    window.hudStore.ammo = (value) => ammo = value;

    let isShow = false;

    serverDonatMultiplier.subscribe(value => {
        if (value > 1) {
            isShow = true;

            setTimeout(() => {
                isShow = false;
            }, 1000 * 30);
        }
    });

</script>
<div class="playerinfo">
    <div class="topinfo">
        <div class="leftti">
        </div>
        <div class="rightti">
           <div class="logo">
            <svg width="170" height="48" viewBox="0 0 262 48" fill="none" xmlns="http://www.w3.org/2000/svg">
                <path d="M21.1864 38.3581C9.55822 38.3581 0 32.1747 0 22.3231C0 10.2183 10.8976 2.20087 24.413 2.20087C36.2847 2.20087 42.0075 8.17467 43.8948 13.7817L32.084 16.9782C31.3534 13.7293 28.1267 11.5284 23.8651 11.5284C17.29 11.5284 12.724 16.3493 12.724 21.5895C12.724 25.5721 16.2551 29.0306 21.8561 29.0306C25.0218 29.0306 28.6747 27.2489 30.0749 24.9956L39.694 30.3406C34.6409 36.6288 26.7265 38.3581 21.1864 38.3581ZM57.0611 11.7904C60.4098 11.7904 63.6973 12.8384 65.5846 15.0917L66.2543 12.4192H77.2128L70.6986 37.7293H59.7399L60.4707 35.0568C57.9134 37.4672 55.5391 38.3581 52.4951 38.3581C45.92 38.3581 41.5366 34.6376 41.5366 27.8253C41.5366 20.8035 46.5897 11.7904 57.0611 11.7904ZM59.0093 20.1223C55.5391 20.1223 52.8604 22.5852 52.8604 25.8341C52.8604 28.3493 55.1129 30.0262 57.7308 30.0262C59.4355 30.0262 60.8968 29.3974 62.1753 28.2969L63.88 21.8515C62.7232 20.7511 60.9577 20.1223 59.0093 20.1223ZM87.7268 37.7293H76.7683L85.7178 2.77729H96.6762L87.7268 37.7293ZM110.391 11.7904C113.739 11.7904 117.027 12.8384 118.914 15.0917L119.584 12.4192H130.542L124.028 37.7293H113.069L113.8 35.0568C111.243 37.4672 108.869 38.3581 105.825 38.3581C99.2496 38.3581 94.8663 34.6376 94.8663 27.8253C94.8663 20.8035 99.9193 11.7904 110.391 11.7904ZM112.339 20.1223C108.869 20.1223 106.19 22.5852 106.19 25.8341C106.19 28.3493 108.443 30.0262 111.06 30.0262C112.765 30.0262 114.226 29.3974 115.505 28.2969L117.209 21.8515C116.053 20.7511 114.287 20.1223 112.339 20.1223ZM178.62 37.7293H167.662L171.071 24.4192C171.193 23.9476 171.436 23.0044 171.436 22.4804C171.436 20.9083 169.914 20.1223 168.027 20.1223C166.2 20.1223 164.8 21.1179 163.826 22.0611L159.808 37.7293H148.85L152.259 24.4192C152.381 23.9476 152.685 22.8996 152.685 22.4804C152.685 21.0131 151.406 20.1223 149.215 20.1223C147.388 20.1223 145.927 21.2227 145.075 22.0611L141.057 37.7293H130.098L136.613 12.4192H147.571L146.78 15.3013C148.423 13.8865 151.102 11.7904 155.425 11.7904C161.817 11.7904 164.313 15.8253 164.313 16.6114C164.313 16.6638 164.313 16.6114 164.313 16.6638C166.627 14.3057 169.488 11.7904 174.237 11.7904C178.985 11.7904 183.369 14.1485 183.369 18.4454C183.369 19.179 183.125 20.2795 183.064 20.4891L178.62 37.7293ZM197.825 10.5852C194.599 10.5852 192.285 8.54149 192.285 6.0786C192.285 2.14847 196.121 0 199.226 0C202.452 0 204.766 2.04366 204.766 4.50655C204.766 8.43668 200.93 10.5852 197.825 10.5852ZM195.695 37.7293H184.736L191.25 12.4192H202.209L195.695 37.7293ZM216.654 38.3581C210.322 38.3581 205.817 36.3668 205.817 31.9651C205.817 31.5983 205.878 30.7074 206.061 29.9738L208.435 20.5939H203.565L205.695 12.4192H210.566L212.331 5.50218H223.29L221.524 12.4192H227.491L225.36 20.5939H219.393L217.811 26.7773C217.689 27.2489 217.628 27.7729 217.628 27.9825C217.628 29.1878 218.48 30.0262 220.368 30.0262C220.915 30.0262 221.707 29.869 221.89 29.7642V37.31C220.733 37.9913 218.663 38.3581 216.654 38.3581ZM222.306 47.3188L225.776 39.3013C226.507 39.5633 227.785 39.6681 228.881 39.6681C230.403 39.6681 231.316 39.3537 231.864 38.6725L232.473 37.8341L227.603 12.4192H238.865L240.692 26.8821L250.128 12.4192H262L241.849 40.8734C238.013 46.3231 234.178 48 228.272 48C226.202 48 224.011 47.7904 222.306 47.3188Z" fill="white"/>
                <path d="M198.763 11.0656C202.384 10.8714 205.249 8.26742 205.161 5.24948C205.074 2.23154 202.068 -0.0575496 198.447 0.136651C194.826 0.330851 191.961 2.9348 192.049 5.95274C192.136 8.97068 195.142 11.2598 198.763 11.0656Z" fill="#00BBFF"/>
                </svg>                                                                                                 
            </div>
            <div class="dopinfo">
                <div class="leftdi">
                    <div class="online">Online: {serverOnline}</div>
                </div>
                <div class="rightdi">
                    <div class="nameserv">Tampa</div>
                    <div class="id">ID: {serverPlayerId} | #{userData.UUID} </div>
                </div>
            </div>
        </div>
    </div>
    <div class="bottominfo">
        <div class="stars" class:newhud__hide={!$isPlayer}>
            {#if $charWanted > 0}
                {#each new Array(6) as e, i}
                    <div class="star" in:fly={{ y: 10, duration: 50 * i }} class:active={i < $charWanted}>
                        <svg width="26" height="24" viewBox="0 0 26 24" fill="none" xmlns="http://www.w3.org/2000/svg">
                            <path d="M13 0L16.7442 7.84656L25.3637 8.98278L19.0582 14.9684L20.6412 23.5172L13 19.37L5.35879 23.5172L6.94177 14.9684L0.636266 8.98278L9.25581 7.84656L13 0Z" fill="white" fill-opacity="0.1"></path>
                        </svg>
                    </div>
                {/each}
            {/if}
        </div>
        {#if ammo > 0}
            <div class="weapons">
                <h1>{itemsInfo[weaponItemId].Name}</h1>
                {#if ammo > 0}
                    <p>{ammo}{#if clipSize > 0 && clipSize < 1000}<b>/{clipSize}</b>{/if}</p>
                {/if}
            </div>
        {/if}
        {#if quest && quest.Title && $isHelp}
        <div class="hud_quest">
            <div class="hud_quest_top">
                <span>{@html quest.Title}</span>
                <h1>{@html quest.Text}</h1>
            </div>
            <div class="hud_quest_bottom">
                <span>Task Info</span>
              </div>
            <!--     <div class="hudevo__quest">
                    <div class="box-flex mb-6">
                        <div class="hudevo__quest_circle"><div class="questcircle purple"></div></div>
                        <div class="hudevo__quest_title">Боевой пропуск</div>
                    </div>
                    <div class="box-flex ml-13 mb-6">
                        <div class="hudevo__quest_square"></div>
                        <div class="hudevo__quest_subtitle">Доберись до Виталия Дебича</div>
                    </div>
                    <div class="box-flex ml-13">
                        <div class="hudevo__quest_button purple">F2</div>
                        <div class="hudevo__quest_info">Информация</div>
                    </div>
                </div>--> 
            </div>
        {/if}
        <!-- бонус -->
  <!--      <div class="bonusra">
            <div class="bonus_top">
                <span>25000</span>
                <svg width="20" height="20" viewBox="0 0 20 20" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <path d="M10 20C15.5228 20 20 15.5228 20 10C20 4.47715 15.5228 0 10 0C4.47715 0 0 4.47715 0 10C0 15.5228 4.47715 20 10 20Z" fill="#00BBFF"/>
                    <path d="M10.74 16.24C6.64 16.24 3.52 13.44 3.52 9.34C3.52 5.22 6.64 2.44 10.74 2.44C13.96 2.44 15.68 4.26 16.56 6.02L13.6 7.42C13.16 6.36 12.02 5.48 10.74 5.48C8.56 5.48 7.02 7.16 7.02 9.34C7.02 11.52 8.56 13.2 10.74 13.2C12.02 13.2 13.16 12.32 13.6 11.26L16.56 12.66C15.7 14.38 13.96 16.24 10.74 16.24Z" fill="white"/>
                    </svg>                   
                <span>БЕСПЛАТНО</span>
            </div>
            <div class="bonus_bottom">
                <span>Осталось отыграть до получения:</span>
                <a> 03:51</a>
            </div>
        </div>-->

    </div>
</div>   

<!--<div class="hudxahzer_playerinfo">
     <div class="hud_logo">
        {#if isShow}
            <div class="donatx2">X2</div>
        {/if}
        <div class="logoh"></div>
     </div>
     <div class="moneynal" class:hudevo__playerinfo_hide={userData["changeMoney"] !== 0}>
        {#if userData["changeMoney"] !== 0}
        <div class="moneypush" style={`color:${userData["changeMoney"] > 0 ? "#c1ff3d" : "#fe5b3b"}`}>{userData["changeMoney"] > 0 ? "+" : "-"}{format("money", userData["changeMoney"])}</div>
        {/if}
        $ <div id="targetMoney">0</div>
     </div>
     <div class="moneybank" class:hudevo__playerinfo_hide={userData["changeBank"] !== 0}>
        {#if userData["changeBank"] !== 0}
        <div class="moneypush" style={`color:${userData["changeBank"] > 0 ? "#c1ff3d" : "#fe5b3b"}`}>{userData["changeBank"] > 0 ? "+" : "-"}{format("money", userData["changeBank"])}</div>
        {/if}
        $ <div id="targetBank">0</div>
     </div>
     {#if ammo > 0}
        <div class="weaponsh">
            <div class="weaponname">{itemsInfo[weaponItemId].Name}</div>
            {#if ammo > 0}
                <div class="weaponammo">{ammo}{#if clipSize > 0 && clipSize < 1000}<b>|{clipSize}</b>{/if}</div>
            {/if}
        </div>
    {/if}

     <div class="playeronline">
        <div class="onlinep">
            <div class="iconka">
                <svg width="9" height="9" viewBox="0 0 9 9" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <circle cx="4.125" cy="4.125" r="4.125" fill="#0091FF" fill-opacity="0.8"/>
                </svg>
            </div>
            <p>{serverOnline}</p>
        </div>
        <div class="idp">
            <div class="iconka">
                <svg width="10" height="10" viewBox="0 0 10 10" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <g clip-path="url(#clip0_75_205)">
                    <path d="M4.93581 4.83533C5.5314 4.83533 6.04714 4.62171 6.46854 4.20025C6.88993 3.77886 7.10355 3.26326 7.10355 2.66759C7.10355 2.07214 6.88993 1.55647 6.46847 1.13494C6.047 0.713615 5.53133 0.5 4.93581 0.5C4.34014 0.5 3.82454 0.713615 3.40314 1.13501C2.98175 1.5564 2.76807 2.07207 2.76807 2.66759C2.76807 3.26326 2.98175 3.77893 3.40321 4.20032C3.82468 4.62164 4.34035 4.83533 4.93581 4.83533Z" fill="#0091FF" fill-opacity="0.8"/>
                    <path d="M8.72883 7.42085C8.71667 7.24548 8.69209 7.05418 8.65591 6.85217C8.61938 6.64865 8.57234 6.45625 8.51604 6.28041C8.45788 6.09865 8.37878 5.91916 8.281 5.74716C8.17951 5.56863 8.06031 5.41318 7.92655 5.28525C7.78668 5.15143 7.61543 5.04383 7.4174 4.96535C7.22006 4.88728 7.00137 4.84772 6.76743 4.84772C6.67555 4.84772 6.5867 4.88542 6.41511 4.99714C6.3095 5.06601 6.18597 5.14566 6.0481 5.23376C5.9302 5.30887 5.77048 5.37926 5.57321 5.44298C5.38074 5.50525 5.18533 5.53684 4.99245 5.53684C4.79957 5.53684 4.60422 5.50525 4.41154 5.44298C4.21448 5.37932 4.05476 5.30894 3.937 5.23382C3.80043 5.14655 3.67683 5.0669 3.56965 4.99707C3.39826 4.88535 3.30934 4.84766 3.21747 4.84766C2.98346 4.84766 2.76483 4.88728 2.56756 4.96542C2.36967 5.04376 2.19835 5.15136 2.05834 5.28532C1.92465 5.41331 1.80538 5.5687 1.70403 5.74716C1.60632 5.91916 1.52722 6.09858 1.46899 6.28047C1.41276 6.45632 1.36572 6.64865 1.32919 6.85217C1.29301 7.05391 1.26842 7.24528 1.25627 7.42106C1.24432 7.59327 1.23828 7.772 1.23828 7.95252C1.23828 8.42232 1.38763 8.80265 1.68213 9.08314C1.97299 9.35993 2.35786 9.50035 2.82587 9.50035H7.15943C7.62745 9.50035 8.01218 9.36 8.30311 9.08314C8.59768 8.80286 8.74702 8.42246 8.74702 7.95245C8.74696 7.77111 8.74084 7.59224 8.72883 7.42085Z" fill="#0091FF" fill-opacity="0.8"/>
                    </g>
                    <defs>
                    <clipPath id="clip0_75_205">
                    <rect width="9" height="9" fill="white" transform="translate(0.5 0.5)"/>
                    </clipPath>
                    </defs>
                </svg>                    
            </div>
            <p>#{serverPlayerId}</p>
        </div>
     </div>
</div>

<div class="hudevo__playerinfo">
    <div class="box-flex mb-5">
        <div class="box-column align-end">
            <div class="hudevo__playerinfo_link">Exsight-RP.com</div>
            <div class="box-flex">
                <div class="hudevo__playerinfo_online hudevo__elementparams paramsright">
                    <span class="hudevoicon-person"></span>#{serverPlayerId}
                </div>
                <div class="hudevo__playerinfo_name">{serverName}</div>
            </div>
        </div>
        <div class="hudevo__playerinfo_logo {isRotate ? "transform" : ""}" on:keypress={() => {}} on:click={()=> secretFunction()}>
            <div class="hudevo__playerinfo_icon"></div>
        </div>
    </div>
    <div class="box-flex mb-5">
        <div class="hudevo__playerinfo_money hudevo__elementparams paramsright">
            <div class="box-flex" class:hudevo__playerinfo_hide={userData["changeMoney"] !== 0}>$ <div id="targetMoney">0</div></div>

            {#if userData["changeMoney"] !== 0}
                <div in:fly={{ x: (userData["changeMoney"] > 0 ? -5 : 5), duration: 250 }}
                    style={`color:${userData["changeMoney"] > 0 ? "#c1ff3d" : "#fe5b3b"}`}>{userData["changeMoney"] > 0 ? "+" : "-"}{format("money", userData["changeMoney"])}</div>
            {/if}
        </div>

        <div class="hudevo__playerinfo_icon"><div class="hudevoicon-wallet"></div></div>
    </div>
    <div class="box-flex mb-5">

        <div class="hudevo__playerinfo_money hudevo__elementparams paramsright">
            <div class="box-flex" class:hudevo__playerinfo_hide={userData["changeBank"] !== 0}>$ <div id="targetBank">0</div></div>

            {#if userData["changeBank"] !== 0}
                <div in:fly={{ x: 5, duration: 250 }}
                    style={`color:${userData["changeBank"] > 0 ? "#c1ff3d" : "#fe5b3b"}`}>{userData["changeBank"] > 0 ? "+" : "-"}{format("money", userData["changeBank"])}</div>
            {/if}
        </div>

        <div class="hudevo__playerinfo_icon"><div class="hudevoicon-bank"></div></div>
    </div>
    <div class="hudevo__weaponbox">
        <div class="hudevo__playerinfo_stars mb-5" class:newhud__hide={!$isPlayer}>
            {#if $charWanted > 0}
                {#each new Array(6) as e, i}
                    <div class="hudevoicon-star" in:fly={{ y: 10, duration: 50 * i }} class:active={i < $charWanted}></div>
                {/each}
            {/if}
        </div>
        {#if ammo > 0}
            <div class="hudevo__playerinfo_weapon hudevo__elementparams paramsright mb-5">
                <div class="hudevo__weapon_image" style="background-image: url('{document.cloud}inventoryItems/items/{weaponItemId}.png')"></div>
            </div>
            <div class="box-flex mb-5" class:newhud__hide={!$isPlayer}>
                {#if ammo > 0}
                    <div class="hudevo__playerinfo_white"><div class="hudevoicon-ammo"></div></div>
                    <div class="hudevo__playerinfo_ammo">{ammo}{#if clipSize > 0 && clipSize < 1000}/{clipSize}{/if}</div>
                {/if}
                <div class="hudevo__playerinfo_red">{itemsInfo[weaponItemId].Name}</div>
            </div>
        {/if}
    </div>
    {#if isShow}
        <div class="hudevo__playerinfo_donate" style="margin-right: -{SafeSone.x}px" in:fly={{ x: -50, duration: 500 }} out:fly={{ x: 50, duration: 250 }}></div>
    {/if}
</div> -->