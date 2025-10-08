const player = mp.players.local;
let isAnimationPlaying = false;

global.binderFunctions.Whistle = () => {
    if (!isAnimationPlaying) {
        isAnimationPlaying = true;

	mp.game.streaming.requestAnimDict("rcmnigel1c");
        player.taskPlayAnim("rcmnigel1c", "hailing_whistle_waive_a", 2.7, 2.7, 2700, 49, 0, false, false, false);

        const animationDuration = 2700;

        setTimeout(() => {
 	    mp.game.streaming.removeAnimDict("rcmnigel1c");
            isAnimationPlaying = false;
        }, animationDuration);
    } else {
    }
};
