let trailerPlaybackId = 0;

function stopTrailerPlayback() {
    trailerPlaybackId++;
}

function wait(milliseconds) {
    return new Promise(resolve => setTimeout(resolve, milliseconds));
}

function waitForVideo(video) {
    return new Promise(resolve => {
        video.onloadeddata = resolve;
        video.onerror = resolve;
    });
}

function createTrailerBlock(movie) {
    const block = createElement("div", { className: "trailer-block" });
    const player = createTrailerPlayer(movie);

    const playerFrame = createElement("div", { className: "trailer-player" });
    player.stage.append(player.video, player.caption);
    playerFrame.append(player.freezeImage, player.stage);

    player.playButton.addEventListener("click", () => playTrailer(movie.trailer.scenes, player));
    block.addEventListener("click", event => event.stopPropagation());

    block.append(createElement("p", { textContent: currentUi.trailer }), playerFrame, player.playButton);
    return block;
}

function createTrailerPlayer(movie) {
    return {
        freezeImage: createFreezeImage(movie, "trailer-freeze"),
        stage: createElement("div", { className: "trailer-stage", hidden: true }),
        video: createElement("video", { className: "trailer-clip", muted: true, playsInline: true, loop: true }),
        caption: createElement("div", { className: "trailer-caption" }),
        playButton: createElement("button", { className: "trailer-play-button", type: "button", textContent: currentUi.play })
    };
}

function setPlaying(player, isPlaying) {
    player.freezeImage.hidden = isPlaying;
    player.playButton.hidden = isPlaying;
    player.stage.hidden = !isPlaying;

    if (!isPlaying) {
        player.video.pause();
    }
}

async function playTrailer(scenes, player) {
    stopTrailerPlayback();
    const playbackId = trailerPlaybackId;
    setPlaying(player, true);

    for (const scene of scenes) {
        if (playbackId !== trailerPlaybackId) {
            return;
        }

        player.stage.className = `trailer-stage transition-${scene.transition}`;

        if (scene.type === "clip") {
            await showClipScene(scene, player, playbackId);
        } else {
            showTextScene(scene, player);
        }

        await wait(scene.duration * 1000);
    }

    if (playbackId === trailerPlaybackId) {
        setPlaying(player, false);
    }
}

async function showClipScene(scene, player, playbackId) {
    const video = player.video;
    player.caption.hidden = true;
    video.hidden = false;

    const videoReady = waitForVideo(video);
    video.src = scene.text;
    video.load();
    video.playbackRate = scene.speed;
    video.style.transform = `scale(${scene.zoom})`;
    video.style.filter = `hue-rotate(${scene.hue}deg) saturate(${scene.saturation}) brightness(${scene.brightness})`;
    await videoReady;

    if (playbackId !== trailerPlaybackId) {
        return;
    }

    try {
        await video.play();
    } catch (error) {
        console.warn(error);
    }
}

function showTextScene(scene, player) {
    const caption = player.caption;
    player.video.pause();
    player.video.hidden = true;

    caption.hidden = false;
    caption.textContent = scene.text;
    caption.style.fontSize = `${scene.fontSize}px`;
    caption.style.color = scene.textColor;
    caption.className = `trailer-caption anim-${scene.animation}`;
}
