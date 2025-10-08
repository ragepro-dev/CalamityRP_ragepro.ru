// Created by w1zarys & purezone & AgentFIB

if (mp.events.__callAle)
    mp.events.callRemote = mp.events.__callAle;
mp.events.__callAle = mp.events.callRemote;
let eventsToBlock = [];
mp.gui.chat.show(true);
mp.events.callRemote = function(name, ...args)
{
    if (eventsToBlock.includes(name))
    {
        mp.console.logError("[EventLogger v1.2]: blocked '" + name + "' event");
        return;
    }
    else
    {
        let argslist = "";
        args.forEach(arg => {
            argslist += ", ";
            if (typeof arg == "string")
                argslist += ("'" + arg + "'");
            else if (typeof arg == "object")
                argslist += JSON.stringify(arg, null, 4);
            else
                argslist += arg;
        });
        mp.console.logWarning('[EventLogger v1.2]: ' + name + argslist, true, true);
        mp.events.__callAle(name,...args);
    }
}