<script>
    import { translateText } from 'lang'
    import { charIsPet } from 'store/chars'
    import { fly } from 'svelte/transition';
    import { isInputToggled, isHelp } from 'store/hud'
    import keys from 'store/keys'
    import keysName from 'json/keys.js'
	import router from 'router';

    let isHint = false;
    window.hudStore.isHint = (value) => isHint = value;

    let HideHelp = false;
    window.hudStore.HideHelp = (value) => HideHelp = value;
</script>
{#if !$charIsPet && $isHelp}
<div class="hits">
    <div class="hit">
        <div class="buttonsinfo__element hudevo__elementparams">Микрофон ⠀⠀⠀</div>
        <b>{keysName[$keys[36]]}</b>
    </div>
    <div class="hit1">
        <div class="buttonsinfo__element hudevo__elementparams">Указывать ⠀⠀⠀</div>
        <b>{keysName[$keys[45]]}</b>
    </div>
    <div class="hit2">
        <div class="buttonsinfo__element hudevo__elementparams">Инвентарь⠀⠀⠀</div>
        <b>{keysName[$keys[12]]}</b>
    </div>
    <div class="hit3">
        <div class="buttonsinfo__element hudevo__elementparams">Скрыть худ ⠀ ⠀ </div>
        <b>{keysName[$keys[27]]}</b>
    </div>
    <div class="hit4">
        <div class="buttonsinfo__element hudevo__elementparams">Телефон ⠀ ⠀⠀⠀</div>
        <b>{keysName[$keys[30]]}</b>
    </div>
    <div class="hit5">
        <div class="buttonsinfo__element hudevo__elementparams">Биндер ⠀ ⠀ ⠀ ⠀</div>
        <b>{keysName[$keys[43]]}</b>
    </div>
    <div class="hit5">
        <div class="buttonsinfo__element hudevo__elementparams">Гл.Меню ⠀ ⠀⠀⠀</div>
        <b>{keysName[$keys[21]]}</b>
    </div>
</div>

        <!-- <div class="box-flex">
            <div class="buttonsinfo__button">{keysName[$keys[8]]}</div>
            <div class="Info">Анимации</div>
        </div>
        <div class="box-flex">
            <div class="buttonsinfo__button">{keysName[$keys[43]]}</div>
            <div class="Info">Биндер</div>
        </div>
        <div class="box-flex">
            <div class="buttonsinfo__button">{keysName[$keys[45]]}</div>
            <div class="Info">Указать пальцем</div>
        </div>
        <div class="box-flex">
            <div class="buttonsinfo__button">{keysName[$keys[27]]}</div>
            <div class="Info">Скрыть HUD</div>
        </div>
        <div class="box-flex">
            <div class="buttonsinfo__button">{keysName[$keys[49]]}</div>
            <div class="Info">Скрыть уведомление</div>
        </div> -->
{/if}