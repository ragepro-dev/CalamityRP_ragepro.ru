<script>
    import { translateText } from 'lang'
	import Authentication from './authentication/index.svelte';
	import Registration from './registration/index.svelte';
	import News from './../news/index.svelte';
    import Restore from './restore/index.svelte';
    import { addListernEvent } from 'api/functions'

    import { isInput, isSend } from '@/views/player/newauthentication/store.js';
    import {accountLogin} from "store/account";

    let PagesSorted = ["News", "Authentication", "Registration", "Restore"];

    const Views = {
        Authentication,
        Registration,
        News,
        Restore
    }
    let SelectViews = "Authentication";

    const OnSelectViews = (view) => {
        if (SelectViews === view)
            return;
        
        SelectViews = view;
    }

    function onClickQ() {
        let index = PagesSorted.findIndex (p => p === SelectViews)
        
        if(--index >= 0) {
            SelectViews = PagesSorted [index];
        }
    }

    function onClickE() {
        let index = PagesSorted.findIndex (p => p === SelectViews)

        if (++index < PagesSorted.length) {
            SelectViews = PagesSorted [index];
        }
    }
    
    const onKeyUp = (event) => {
        if ($isInput)
            return;
        const { keyCode } = event;
        
        if(keyCode == 81) {
            onClickQ ();
        } else if(keyCode == 69) { 
            onClickE ();
        }
    }

    addListernEvent ("isSendEmailMessage", (toggled) => {
        isSend.set (toggled)
    })

    accountLogin.subscribe((value) => {
        if (value == -99) return;
        if (value == -1 || value == "-1") {
            SelectViews = "Registration";
            PagesSorted = ["News", "Registration"];
        }
        else {
            SelectViews = "Authentication";
            PagesSorted = ["News", "Authentication", "Restore"];
        }
    });
</script>

<div>
    
</div>