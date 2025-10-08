<script>
    import { translateText } from 'lang'
    import './assets/css/iconsarenda.css'
    import './assets/css/main.sass'
    import './assets/css/main.css'
	import { fade } from 'svelte/transition';
    import { accountVip } from 'store/account'
    import { charMoney, charLVL } from 'store/chars'
    import rangeslider from 'components/rangeslider/index'
    import { format } from 'api/formatter'
    import { executeClient } from 'api/rage'
    export let viewData;

    if (!viewData) viewData = '[]';

    let HourValue = 0;

    const VehicleArray = JSON.parse (viewData);

    let SelectVehicle = -1;

    const onAction = (number, func) => {
        executeClient ("client.vehicle.action1", number, func);
        onExit ();
    }

    const onExit = () => {        
        executeClient ('client.vehiclespawn.exit');
    }



    const handleKeyDown = (event) => {
        const { keyCode } = event;
        if (keyCode !== 27) return;

        if (SelectVehicle !== -1) SelectVehicle = -1;
        else onExit ();
    }

</script>

<svelte:window on:keyup={handleKeyDown}/>

<div id="air-page">
    <div class="arenda" class:nonactive={SelectVehicle !== -1}>
        <div class="esc" on:click={onExit}>ESC</div>
        <div class="esctxt"><h1>Выход</h1></div>
        <div class="btnka"><img src="https://i.imgur.com/vCXF5zz.png" alt="all"><h1>Все</h1></div>
        <div class="arenda-main">
            {#each VehicleArray as item, index}
            <div class="arenda-main__element">
                <div class="arenda-main__title">{item.Model}</div>
                <div class="arenda-main__price">{item.IsSpawn ? "Вызван" : ""}</div>
                <div class="arenda-main__img" style="background-image: url({document.cloud}inventoryItems/vehicle/{item.Model.toLowerCase()}.png)" />
                <div class="arenda-main__button" on:click={() => SelectVehicle = index}>
                    {translateText('vehicle', 'Действие')}
                </div>
            </div>
            {/each}
        </div>
    </div>
    {#if SelectVehicle !== -1}
    <div class="props-arenda">
        <div class="arenda-customize" transition:fade={{duration: 200}}>
            <div class="arenda-customize__title">{translateText('vehicle', 'Действие')}</div>
            <div class="arenda-customize__subtitle">{VehicleArray [SelectVehicle].Model}</div>
            <div class="arenda-customize__img" style="background-image: url({document.cloud}inventoryItems/vehicle/{VehicleArray [SelectVehicle].Model.toLowerCase()}.png)" />
            {#if !VehicleArray [SelectVehicle].IsSpawn}
                <div class="arenda-customize__button" on:click={() => onAction (VehicleArray [SelectVehicle].Number, "spawn1")}>
                    {translateText('vehicle', 'Вызвать')}
                </div>
            {:else}
                <!--<div class="arenda-customize__button"
                     on:click={() => onAction (VehicleArray [SelectVehicle].Number, "repair")}>
                    Восстановить (10$)
                </div>
                <div class="arenda-customize__button"
                     on:click={() => onAction (VehicleArray [SelectVehicle].Number, "key")}>
                    Получить дубликат ключа
                </div>
                <div class="arenda-customize__button"
                     on:click={() => onAction (VehicleArray [SelectVehicle].Number, "changekey")}>
                    Сменить замки (100$)
                </div>-->
                <!--<div class="arenda-customize__button"
                     on:click={() => onAction (VehicleArray [SelectVehicle].Number, "evac1")}>
                     {translateText('vehicle', 'Эвакуировать')}
                </div>-->
                <!--<div class="arenda-customize__button"
                     on:click={() => onAction (VehicleArray [SelectVehicle].Number, "gps")}>
                    Отметить в GPS
                </div>-->
            {/if}
            <div class="arenda-customize__exit" on:click={() => SelectVehicle = -1}>Закрыть</div>
        </div>
    </div>
    {/if}
</div>