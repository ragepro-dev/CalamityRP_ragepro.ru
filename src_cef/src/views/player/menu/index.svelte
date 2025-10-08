<script>
    import { translateText } from 'lang'
    import './main.sass';
    import './main.css';
    import './inventory.css';
    import './fonts/inv/style.css';
    import './fonts/items/style.css';
    import './fonts/gamemenu/style.css';
    import './fonts/Gilroy/stylesheet.css';
    import './fonts/SFPro/stylesheet.css';

    import { serverDateTime, isEvent } from 'store/server'
    import { charData } from 'store/chars';
    import { accountRedbucks } from 'store/account'
    import { format } from 'api/formatter'
    import { executeClient } from 'api/rage'
    import { otherStatsData } from 'store/account'

    export let visible;

    let UseVisible = visible;


    import { onInputBlur } from './elements/fractions/data'

    $: {
        if (UseVisible != visible) {
             UseVisible = visible;
            if (!visible) {
                selectView = "Inventory";
                onInputBlur ();
            }
        }
    }

    $: {
        if (UseVisible != visible) {
            if (visible && $otherStatsData.Name/* && $otherStatsData.UUID !== selectCharData.UUID*/) {
                selectCharData = $otherStatsData;
            } else if (visible && !$otherStatsData.Name && selectCharData !== $charData) {
                selectCharData = $charData;
            } else if (!visible && $otherStatsData.Name) {
                selectCharData = $charData;
                window.accountStore.otherStatsData ('{}');
            }
        }
    }
    
    let selectCharData = $charData; 
    let NamePlayer = selectCharData.Name;
    console.log(NamePlayer);
    let selectView = "Inventory";

    import Inventory from "./elements/inventory/inventory.svelte";
    import Stats from "./elements/stats.svelte";
    import Settings from "./elements/settings/index.svelte";
    import Quests from "./elements/quests/index.svelte";
    import Events from "./elements/events.svelte";
    import Support from "./elements/support/index.svelte";
    import RewardsList from "./elements/rewardslist/index.svelte";
    import Table from "./elements/fractions/index.svelte";


    const Views = {
        Stats,
        Settings,
        Quests,
        Events,
        Support,
        RewardsList,
        Fractions: Table,
        Organization: Table,
    }
 
    
    window.gameMenuViewIN = (wiew) => {
        selectView = wiew;
    }
    const defaultSorted = ["Stats", "Settings", "Quests", "RewardsList", "Fractions", "Organization", "Events"];
    let _pagesSorted = ["Stats", "Settings", "Quests", "RewardsList"];
    let PagesSorted = ["Stats", "Settings", "Quests", "RewardsList"];

    const updatePage = (name, value) => {

        const index = _pagesSorted.indexOf(name)

        if (index !== -1 && !value)
            _pagesSorted.splice(index, 1);
        else if (index === -1 && value)
            _pagesSorted.push(name)

        let sorted = [];

        defaultSorted.forEach((value) => {
            if (_pagesSorted.includes (value))
                sorted.push(value)
        })

        PagesSorted = sorted;
    }

    import { charFractionID, charOrganizationID } from 'store/chars'


    isEvent.subscribe(value => {
        updatePage ("Events", value);
    });
    charFractionID.subscribe(value => {
        updatePage ("Fractions", value > 0);
    });
    charOrganizationID.subscribe(value => {
        updatePage ("Organization", value > 0);
    });

    let isFocusInput = false;

    window.onFocusInput = (value) => isFocusInput = value;

    let timerId = null;

    const onOpenBattlePass = () => {
        executeClient ("client.battlepass.open");
    }
    
    const onKeyUp = (event) => {
        if (isFocusInput)
            return;

        if (!visible) return;
        else if (TimeQE > new Date().getTime()) return;

        const { keyCode } = event;
        
        if(keyCode == 81) {
            onClickQ ();
        } else if(keyCode == 69) { 
            onClickE ();
        }
    }
</script>
<svelte:window on:keyup={onKeyUp} />
<div style="display: {visible ? 'flex' : 'none'}">
        <div class="inventoryhax" class:active={selectView === "Inventory"}>
            <div class="invhax_menu">
                <div id="box-menu">
                    <Inventory {NamePlayer} visible={selectView === "Inventory"} />
                </div>
            </div>
        </div>
        <div class="playermenuhax" class:active={selectView != "Inventory"}>
            <div class="headerpl">
                <div class="topheaderp">
                    <div class="Usernamep">
                            <h1>PLAYERMENU</h1>
                        <p><span class="lefttpl"></span>{selectCharData.Login}<span class="rightpl"></span></p>
                    </div>
                    <div class="navmenupl">
                        <div class="itempl" class:active={selectView === "Stats"} on:keypress={() => {}} on:click={() => window.gameMenuViewIN ("Stats")}>
                            <p>{translateText('player1', 'Статистика')}</p>
                        </div>
                        <div class="itempl"  class:active={selectView === "Settings"} on:keypress={() => {}} on:click={() => window.gameMenuViewIN ("Settings")}>
                            <p>{translateText('player1', 'Настройки')}</p>
                        </div>
                        <div class="itempl" class:active={selectView === "Quests"} on:keypress={() => {}} on:click={() => window.gameMenuViewIN ("Quests")}>
                            <p>{translateText('player1', 'Квесты')}</p>
                        </div>
                        <div class="itempl" class:active={selectView === "RewardsList"} on:keypress={() => {}} on:click={() => window.gameMenuViewIN ("RewardsList")}>
                            <p>{translateText('player1', 'Ежедневные награды')}</p>
                        </div>
                        {#if PagesSorted.includes("Fractions")}
                            <div class="itempl" class:active={selectView === "Fractions"} on:keypress={() => {}} on:click={() => window.gameMenuViewIN ("Fractions")}>
                                <p>{translateText('player1', 'Фракция')}</p>
                            </div>
                        {/if}
                        <div class="itempl" class:active={selectView === "Fractions"} on:keypress={() => {}} on:click={() => window.gameMenuViewIN ("Fractions")}>
                            <p>{translateText('player1', 'Фракция')}</p>
                        </div>
                        {#if PagesSorted.includes("Organization")}
                            <div class="itempl" class:active={selectView === "Organization"} on:keypress={() => {}} on:click={() => window.gameMenuViewIN ("Organization")}>
                                <p>{translateText('player1', 'Организация')}</p>
                            </div>
                        {/if}
                        <div class="itempl" on:keypress={() => {}} on:click={onOpenBattlePass}>
                            <p>WINTER PASS</p>
                        </div>
                    </div>
                    <div class="balancuser">
                        <h1>Balance:</h1>
                        <p>{format("money", $accountRedbucks)}</p>
                    </div>
                    <div class="logo"></div>
                </div>
                <div class="lineheader"></div>
            </div>
            <div class="selectermenu">
                <div id="box-menu">
                    <svelte:component this={Views[selectView]} {visible} {selectView} />
                </div>
            </div>
        </div>
</div>