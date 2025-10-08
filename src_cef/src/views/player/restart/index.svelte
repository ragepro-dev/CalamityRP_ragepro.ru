<script>
    import './main.sass'
    import {format} from "api/formatter";
    import { executeClient } from "api/rage";
    export let viewData;


    let InputValue = ""

    const OnSubmitMessage = () => {
        if(InputValue) {
            let message = format("stringify", InputValue);
            InputValue = "";
        }
    }

    const handleKeyUp = (e) => {
        switch(e.keyCode) {
            case 13:
                OnSubmitMessage();
                break;
        }
    }

    let Messages = []
    const AddChatMessage = (name, text) => {
        text = format("parse", text);

        if (Messages.length > 150) {
            Messages.shift();
        }

        Messages = [...Messages, {name: name, text: text}];

        setTimeout(() => OnScrollDown(), 0);
    };

    import { addListernEvent } from 'api/functions';
    addListernEvent ("restart.addMessage", AddChatMessage)

    let chatElement;
    const OnScrollDown = () => {
        if (chatElement) {
            chatElement.scrollTop = chatElement.scrollHeight;
        }
    }
</script>

<svelte:window on:keyup={handleKeyUp}/>

<div id="restartchat">
   <div class="restartchat__block">
       <div class="restartchat__header">
           {viewData}
       </div>
   </div>
</div>