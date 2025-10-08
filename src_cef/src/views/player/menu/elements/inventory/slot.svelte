<script>
    import { ItemType, itemsInfo, ItemId } from 'json/itemsInfo.js'
    import { getPng } from './getPng.js'

    export let item;
    export let defaultIcon;
    export let defaultName;
    export let defaultStyle;

    let iconInfo = itemsInfo [item.ItemId];

    $: if (item) 
        iconInfo = itemsInfo [item.ItemId];
        
    const Bool = (text) => {
        return String(text).toLowerCase() === "true";
    }

    const GetClothesClass = (_iconInfo, _item) => {
        if (_iconInfo.functionType === ItemType.Clothes && _item.ItemId != -5 && _item.ItemId != -9 && _item.ItemId != -1 && _item.Data.split("_").length >= 2) {
            return Bool(item.Data.split("_")[2]) ? "clothesM" : "clothesF"
        }
        return "";
    }

</script>
{#if item && item.ItemId != 0}
    <div class="item" class:active={item.active} class:anim={item.anim} class:noAnim={!item.anim} class:noUse={!item.use} on:mousedown on:mouseup on:mouseenter on:mouseleave>
        <img src="{getPng(item, iconInfo)}" alt="">
        {#if defaultIcon === undefined && item.Count > 1 && item.ItemId !== 19 && iconInfo.functionType !== ItemType.Clothes && iconInfo.functionType !== ItemType.Weapons}<span>{item.Count}</span>{/if}
        {#if (item.ItemId === 19) && item.Data.split("_") && item.Data.split("_").length >= 1}<span>{item.Data.split("_")[0]}</span>{/if}
        {#if defaultIcon === undefined && iconInfo.functionType === 1 && item.ItemId != -5 && item.ItemId != -9 && item.ItemId != -1 && item.Data.split("_").length >= 2}<span>{Bool(item.Data.split("_")[2]) ? "М" : "Ж"}</span>{/if}
        {#if defaultIcon === undefined && item.ItemId == -9}<span>{item.Data}</span>{/if}
        {#if defaultIcon === undefined && item.ItemId == ItemId.SimCard}<span>{item.Data}</span>{/if}
        {#if defaultIcon === undefined && item.ItemId == ItemId.VehicleNumber}<span>{item.Data}</span>{/if}
    </div>
{:else}
    <div class="item" class:active={item.active} class:anim={item.anim} class:noAnim={!item.anim} class:noUse={!item.use} on:mousedown on:mouseup on:mouseenter on:mouseleave>
    </div>
{/if}
