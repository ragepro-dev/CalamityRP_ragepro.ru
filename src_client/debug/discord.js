gm.discord = (detailedStatus) => {
    let state = "на Calamity Rp";

    if (global.localplayer && typeof global.localplayer.remoteId !== "undefined")
        state = translateText('на Calamity под ID {0}', global.localplayer.remoteId);

    mp.discord.update(detailedStatus, state);
}

global.discordDefault = () => {
    gm.discord(translateText('Наслаждается жизнью'))
};

discordDefault ();