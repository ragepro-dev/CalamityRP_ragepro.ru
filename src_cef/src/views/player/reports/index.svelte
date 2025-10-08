<script>
    import { executeClient } from 'api/rage'
    import RALogo from './images/ra-logo.png'
    import './css/main.css'
    import palaca from './palaca.png'
    import strela from './strela.png'
    import { selected, reportsData, text } from './index'
    import { onDestroy } from 'svelte'
    
    let
        reports = [],
        answer = $text;

    onDestroy(() => {
        text.set(answer) 
    });

    reportsData.subscribe(value => {
		reports = value;
    });
    
    const func = (funcName) => {
        const report = $selected;
        if (!report) return;
        executeClient ("funcreport", report.id, funcName);
    }

    let antiSpam = new Date().getTime();
    const onSelectReport = (report, index) => {
        if (report.blocked) return;
        else if ($selected) return;
        else if (new Date().getTime() - antiSpam < 500) return;
        antiSpam = new Date().getTime();

        selected.set (report);
        //if (index != undefined && reports[index]) {
        //    reports[index].blocked = true; onSendAnswer
        //    reports[index].blockedBy = $charName;
        //}
        executeClient ("takereport", report.id);
    }

    function handleKeyPress(event) {
        if (event.key === 'Enter') {
            onSendAnswer = true;
        }
    }

    let onSendAnswer = (report) => {
        if (!report) return;
        else if (!answer) return;
        
        executeClient ("sendreport", report.id, answer);
        selected.set(false);
        answer = "";
    }

    const onReturnReport = (report) => {
        if (!report) return;

        //const index = reports.findIndex(r => r.id == report.id);
        //if (index != undefined && reports[index]) {
        //    reports[index].blocked = false;
        //    reports[index].blockedBy = "";
        //}
        executeClient ("takereport", report.id);
        selected.set(false);
        answer = "";
    }

    const exitReport = () => {
        executeClient ("exitreport");
    }

    const onKeyBan = (e, event) => {
        if (event.key === 'Enter') {
            if (!report) return;
            else if (!answer) return;
        
            executeClient ("sendreport", report.id, answer);
            selected.set(false);
            answer = "";
        }
    }
</script>

<div class="report-wrapper">
    <div class="ticketfull">
        <div class="ticketinside">
            <div class="report">
                <div class="boxes">
                    <div class="boxreports1">
                        {#each reports as report, index}
                            <div class="onereport" on:click={e => onSelectReport(report, index)}>
                                <div class="reportinfo">
                                    <p class="tasknumber">№ {report.id} {report.text} {report.author}</p>
                                    
                                </div>
                                <div class="reporttasks">
                                    <p>{report.text}</p>
                                </div>
                                {#if report.blocked}
                                <div class="reportsadmin">
                                    <div class="adminname">
                                        <p>{report.blockedBy}</p>
                                    </div>
                                </div>
                                {/if} 
                            </div>
                        {/each}
                    </div>
                </div>
            </div>
            <div class="answer">
                <div class="boxes">
                    <div class="boxreports">
                        {#if $selected}
                        <div class="task" style="position:absolute;margin-top: -40px;">Вопрос № {$selected.id}1</div>
                        <div class="onereport" style="position:absolute;width:627px;margin-left: -12px;margin-top: 30px;background-color:#E0015B;">
                            <div class="reportinfo">
                                <p class="tasknumber">№ {$selected.id}</p> {$selected.author} {$selected.text}
                                
                            </div>
                            <div class="reporttasks">
                                <p>{$selected.text}</p>
                            </div>
                        </div>
                        {/if}
                    </div>
                </div>
                <div class="answertoquestion">
                    <div class="textquestion">
                        <!-- <form action="javascript:void(0);">
                            <span class="user" placeholder="Ответ..."></span>
                        </form> -->
                        <form action="javascript:void(0);">
                            <textarea class="user" style="padding-top:18px;font-family: 'Montserrat';" onKeyPress={e => onKeyBan(e)} ref="answerBox" bind:value={answer} placeholder="Ответ..."  wrap="soft" cols="30" rows="5"></textarea>
                            <img src={strela} alt="strela" on:click={e => onSendAnswer($selected)} style="position:absolute;margin-left:10%;margin-top:18px;">
                        </form>
                    </div>
                    <div class="buttonquestion">
                            <!-- <button class="buttonone" on:click={e => onSendAnswer($selected)}>Ответить</button> -->
                        <div class="box-flex" style="margin-top: -10.7%;margin-left: 38px;">
                            <button class="buttonone min" style="width:148px;" on:click={e => func("metp")}>Телепортировать к себе</button>
                            <button class="buttonone min" on:click={e => func("tp")}>Телепортация</button>
                            <button class="buttonone min" on:click={e => func("sp")}>Следить</button>
                            <button class="buttononek" on:click={e => onReturnReport($selected)}>Вернуть</button>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="palaca"><img src={palaca} alt="palaca" style="position:absolute;left:38%;"></div>
</div>
</div>