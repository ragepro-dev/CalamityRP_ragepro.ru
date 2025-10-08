<script>
    import { translateText } from 'lang'
    import { accountIsSession } from 'store/account'
    import { executeClient } from 'api/rage'
    import InputCustom from 'components/input/index.svelte'
    import { accountLogin } from 'store/account'
    import { onMount } from 'svelte'
    export let OnSelectViews;
    let loginInput;
    let loginIsFocus = false;
    let passwordInput;
    let passwordIsFocus = false;

    onMount (() => {
        accountLogin.subscribe((value) => {
            if (value == -99) return;
            if (value == -1 || value == "-1") loginIsFocus = true;
            else {
                passwordIsFocus = true;
                loginInput = value;
            }
        });
    });

    const onLogin = () => {
        if (loginInput && passwordInput && !$accountIsSession && loginInput.length && passwordInput.length && $accountLogin !== -99) 
            executeClient ("client:OnSignInv2", loginInput, passwordInput);
    }


    let language = "?";

    const onKeyUp = (event) => {

		const { keyCode } = event;
        if (keyCode === 13)
            onLogin ();
    }
</script>