const languageSelect = document.getElementById("languageSelect");
const seedInput = document.getElementById("seedInput");
const randomSeedButton = document.getElementById("randomSeedButton");
const likesInput = document.getElementById("likesInput");
const reviewsInput = document.getElementById("reviewsInput");
const movieTableBody = document.getElementById("movieTableBody");
const pageLabel = document.getElementById("pageLabel");
const previousPageButton = document.getElementById("previousPageButton");
const nextPageButton = document.getElementById("nextPageButton");
const tableView = document.getElementById("tableView");
const galleryView = document.getElementById("galleryView");
const tableViewButton = document.getElementById("tableViewButton");
const galleryViewButton = document.getElementById("galleryViewButton");
const movieGallery = document.getElementById("movieGallery");
const gallerySentinel = document.getElementById("gallerySentinel");

let currentUi = null;
let currentPage = 1;
let currentView = "table";
let galleryPage = 0;
let galleryMovies = [];
let isLoadingGallery = false;
let isReloadingGallery = false;
let expandedTableIndexes = [];
let expandedGalleryIndexes = [];
let trailerPlaybackId = 0;

function createRandomSeed() {
    const bytes = new Uint8Array(6);
    crypto.getRandomValues(bytes);

    let value = 0;
    for (let i = 0; i < bytes.length; i++) {
        value = value * 256 + bytes[i];
    }

    return String(value);
}

function clampAverage(input) {
    let value = Number(input.value);
    if (Number.isNaN(value)) {
        value = 0;
    }

    if (value < 0) {
        value = 0;
    }

    if (value > 10) {
        value = 10;
    }

    input.value = String(value);
    return value;
}

async function loadLanguageNames() {
    const response = await fetch("/api/languages");
    const names = await response.json();
    const selectedLocale = languageSelect.value;

    languageSelect.innerHTML = "";
    const localeCodes = Object.keys(names);
    for (let i = 0; i < localeCodes.length; i++) {
        const localeCode = localeCodes[i];
        const option = document.createElement("option");
        option.value = localeCode;
        option.textContent = names[localeCode];
        languageSelect.appendChild(option);
    }

    languageSelect.value = selectedLocale;
}

async function loadLocale() {
    const localeCode = languageSelect.value;
    const response = await fetch("/api/locale?locale=" + encodeURIComponent(localeCode));
    const localeData = await response.json();
    currentUi = localeData.ui;
    applyUiText();
}

function applyUiText() {
    document.title = currentUi.pageTitle;
    document.getElementById("languageLabel").textContent = currentUi.language;
    document.getElementById("seedLabel").textContent = currentUi.seed;
    randomSeedButton.textContent = currentUi.randomSeed;
    document.getElementById("likesLabel").textContent = currentUi.likes;
    document.getElementById("reviewsLabel").textContent = currentUi.reviews;
    tableViewButton.textContent = currentUi.table;
    galleryViewButton.textContent = currentUi.gallery;
    document.getElementById("indexHeader").textContent = currentUi.index;
    document.getElementById("titleHeader").textContent = currentUi.title;
    document.getElementById("actorsHeader").textContent = currentUi.actors;
    document.getElementById("yearHeader").textContent = currentUi.year;
    document.getElementById("genreHeader").textContent = currentUi.genre;
    previousPageButton.textContent = currentUi.previous;
    nextPageButton.textContent = currentUi.next;
    document.getElementById("videoCreditLink").textContent = currentUi.videoCredit;
    updatePaginationControls();

    if (languageSelect.value === "ru-RU") {
        document.documentElement.lang = "ru";
    } else {
        document.documentElement.lang = "en";
    }

    if (galleryMovies.length > 0) {
        renderGallery();
    }
}

function updatePaginationControls() {
    if (currentUi != null) {
        pageLabel.textContent = currentUi.page + " " + currentPage;
    }

    previousPageButton.disabled = currentPage === 1;
}

async function fetchMovies(pageNumber) {
    const localeCode = languageSelect.value;
    const seedText = seedInput.value;
    clampAverage(likesInput);
    clampAverage(reviewsInput);

    const likesAverage = clampAverage(likesInput);
    const reviewsAverage = clampAverage(reviewsInput);
    const url = "/api/movies?locale=" + encodeURIComponent(localeCode)
        + "&seed=" + encodeURIComponent(seedText)
        + "&page=" + pageNumber
        + "&likes=" + encodeURIComponent(String(likesAverage))
        + "&reviews=" + encodeURIComponent(String(reviewsAverage));
    const response = await fetch(url);
    return await response.json();
}

async function loadMovies() {
    const movies = await fetchMovies(currentPage);
    renderTable(movies);
    updatePaginationControls();
}

function renderTable(movies) {
    movieTableBody.innerHTML = "";

    for (let i = 0; i < movies.length; i++) {
        const movie = movies[i];
        const row = document.createElement("tr");
        row.className = "movie-row";

        const indexCell = document.createElement("td");
        indexCell.textContent = movie.index;
        row.appendChild(indexCell);

        const titleCell = document.createElement("td");
        titleCell.textContent = movie.title;
        row.appendChild(titleCell);

        const actorsCell = document.createElement("td");
        actorsCell.textContent = movie.actors.join(", ");
        row.appendChild(actorsCell);

        const yearCell = document.createElement("td");
        yearCell.textContent = movie.year;
        row.appendChild(yearCell);

        const genreCell = document.createElement("td");
        genreCell.textContent = movie.genre;
        row.appendChild(genreCell);

        row.addEventListener("click", function () {
            toggleTableDetails(movie);
        });

        movieTableBody.appendChild(row);

        if (expandedTableIndexes.indexOf(movie.index) !== -1) {
            movieTableBody.appendChild(createTableDetailsRow(movie));
        }
    }
}

function toggleTableDetails(movie) {
    stopTrailerPlayback();
    const existingIndex = expandedTableIndexes.indexOf(movie.index);
    if (existingIndex === -1) {
        expandedTableIndexes.push(movie.index);
    } else {
        expandedTableIndexes.splice(existingIndex, 1);
    }

    loadMovies();
}

function createTableDetailsRow(movie) {
    const detailsRow = document.createElement("tr");
    detailsRow.className = "movie-details-row";

    const detailsCell = document.createElement("td");
    detailsCell.colSpan = 5;
    detailsCell.appendChild(createMovieDetails(movie));
    detailsRow.appendChild(detailsCell);

    return detailsRow;
}

function stopTrailerPlayback() {
    trailerPlaybackId++;
}

function wait(milliseconds) {
    return new Promise(function (resolve) {
        setTimeout(resolve, milliseconds);
    });
}

function waitForVideo(video) {
    return new Promise(function (resolve) {
        video.onloadeddata = function () {
            resolve();
        };

        video.onerror = function () {
            resolve();
        };
    });
}

function createTrailerBlock(movie) {
    const trailerBlock = document.createElement("div");
    trailerBlock.className = "trailer-block";

    const trailerTitle = document.createElement("p");
    trailerTitle.textContent = currentUi.trailer;
    trailerBlock.appendChild(trailerTitle);

    const player = document.createElement("div");
    player.className = "trailer-player";

    const freezeImage = document.createElement("img");
    freezeImage.className = "trailer-freeze";
    freezeImage.src = movie.freezeFrameUrl;
    freezeImage.alt = movie.title;
    player.appendChild(freezeImage);

    const stage = document.createElement("div");
    stage.className = "trailer-stage";
    stage.hidden = true;

    const clipVideo = document.createElement("video");
    clipVideo.className = "trailer-clip";
    clipVideo.muted = true;
    clipVideo.playsInline = true;
    clipVideo.loop = true;
    stage.appendChild(clipVideo);

    const caption = document.createElement("div");
    caption.className = "trailer-caption";
    stage.appendChild(caption);

    player.appendChild(stage);
    trailerBlock.appendChild(player);

    const playButton = document.createElement("button");
    playButton.className = "trailer-play-button";
    playButton.type = "button";
    playButton.textContent = currentUi.play;
    playButton.addEventListener("click", function (event) {
        event.stopPropagation();
        playTrailer(movie, freezeImage, stage, clipVideo, caption, playButton);
    });
    trailerBlock.appendChild(playButton);

    trailerBlock.addEventListener("click", function (event) {
        event.stopPropagation();
    });

    return trailerBlock;
}

async function playTrailer(movie, freezeImage, stage, clipVideo, caption, playButton) {
    stopTrailerPlayback();
    const playbackId = trailerPlaybackId;

    freezeImage.hidden = true;
    stage.hidden = false;
    playButton.hidden = true;

    const scenes = movie.trailer.scenes;
    for (let i = 0; i < scenes.length; i++) {
        if (playbackId !== trailerPlaybackId) {
            return;
        }

        const scene = scenes[i];
        stage.className = "trailer-stage";
        if (scene.transition === "fade" || scene.transition === "wipe") {
            stage.classList.add("transition-" + scene.transition);
        }

        if (scene.type === "clip") {
            caption.hidden = true;
            clipVideo.hidden = false;
            const videoReady = waitForVideo(clipVideo);
            clipVideo.src = scene.text;
            clipVideo.load();
            clipVideo.playbackRate = scene.speed;
            clipVideo.style.transform = "scale(" + scene.zoom + ")";
            clipVideo.style.filter = "hue-rotate(" + scene.hue + "deg) saturate(" + scene.saturation + ") brightness(" + scene.brightness + ")";
            await videoReady;

            if (playbackId !== trailerPlaybackId) {
                return;
            }

            try {
                await clipVideo.play();
            } catch (error) {
            }
        } else {
            clipVideo.pause();
            clipVideo.hidden = true;
            caption.hidden = false;
            caption.textContent = scene.text;
            caption.style.fontSize = scene.fontSize + "px";
            caption.style.color = scene.textColor;
            caption.className = "trailer-caption anim-" + scene.animation;
        }

        await wait(scene.duration * 1000);
    }

    if (playbackId !== trailerPlaybackId) {
        return;
    }

    clipVideo.pause();
    stage.hidden = true;
    freezeImage.hidden = false;
    playButton.hidden = false;
}

function createMovieDetails(movie) {
    const details = document.createElement("div");
    details.className = "movie-details";
    details.appendChild(createTrailerBlock(movie));

    const likesText = document.createElement("p");
    likesText.textContent = currentUi.likesCount + ": " + movie.likes;
    details.appendChild(likesText);

    const reviewsTitle = document.createElement("p");
    reviewsTitle.textContent = currentUi.reviewsCount + ": " + movie.reviews.length;
    details.appendChild(reviewsTitle);

    const reviewsList = document.createElement("ul");
    for (let i = 0; i < movie.reviews.length; i++) {
        const reviewItem = document.createElement("li");
        reviewItem.textContent = movie.reviews[i];
        reviewsList.appendChild(reviewItem);
    }
    details.appendChild(reviewsList);

    return details;
}

function renderGallery() {
    movieGallery.innerHTML = "";

    for (let i = 0; i < galleryMovies.length; i++) {
        const movie = galleryMovies[i];
        const card = document.createElement("article");
        card.className = "movie-card";

        const freezeImage = document.createElement("img");
        freezeImage.className = "gallery-freeze";
        freezeImage.src = movie.freezeFrameUrl;
        freezeImage.alt = movie.title;
        card.appendChild(freezeImage);

        const indexText = document.createElement("p");
        indexText.textContent = currentUi.index + " " + movie.index;
        card.appendChild(indexText);

        const titleText = document.createElement("h2");
        titleText.textContent = movie.title;
        card.appendChild(titleText);

        const actorsText = document.createElement("p");
        actorsText.textContent = currentUi.actors + ": " + movie.actors.join(", ");
        card.appendChild(actorsText);

        const yearText = document.createElement("p");
        yearText.textContent = currentUi.year + ": " + movie.year;
        card.appendChild(yearText);

        const genreText = document.createElement("p");
        genreText.textContent = currentUi.genre + ": " + movie.genre;
        card.appendChild(genreText);

        card.addEventListener("click", function () {
            toggleGalleryDetails(movie.index);
        });

        if (expandedGalleryIndexes.indexOf(movie.index) !== -1) {
            card.appendChild(createMovieDetails(movie));
        }

        movieGallery.appendChild(card);
    }
}

function toggleGalleryDetails(movieIndex) {
    stopTrailerPlayback();
    const existingIndex = expandedGalleryIndexes.indexOf(movieIndex);
    if (existingIndex === -1) {
        expandedGalleryIndexes.push(movieIndex);
    } else {
        expandedGalleryIndexes.splice(existingIndex, 1);
    }

    renderGallery();
}

async function loadNextGalleryPage() {
    if (isLoadingGallery) {
        return;
    }

    isLoadingGallery = true;
    galleryPage = galleryPage + 1;
    const movies = await fetchMovies(galleryPage);

    for (let i = 0; i < movies.length; i++) {
        galleryMovies.push(movies[i]);
    }

    renderGallery();
    isLoadingGallery = false;
    await fillGalleryIfNeeded();
}

async function fillGalleryIfNeeded() {
    if (currentView !== "gallery" || isLoadingGallery) {
        return;
    }

    const sentinelPosition = gallerySentinel.getBoundingClientRect();
    if (sentinelPosition.top < window.innerHeight + 200) {
        await loadNextGalleryPage();
    }
}

async function resetGallery() {
    galleryPage = 0;
    galleryMovies = [];
    movieGallery.innerHTML = "";
    window.scrollTo(0, 0);

    if (currentView === "gallery") {
        await loadNextGalleryPage();
    }
}

async function reloadGalleryKeepingScroll() {
    const loadedPages = galleryPage;
    const scrollPosition = window.scrollY;
    const reloadedMovies = [];

    isReloadingGallery = true;

    for (let page = 1; page <= loadedPages; page++) {
        const movies = await fetchMovies(page);
        for (let i = 0; i < movies.length; i++) {
            reloadedMovies.push(movies[i]);
        }
    }

    galleryMovies = reloadedMovies;
    galleryPage = loadedPages;
    renderGallery();
    isReloadingGallery = false;
    window.scrollTo(0, scrollPosition);
}

function showTableView() {
    stopTrailerPlayback();
    currentView = "table";
    tableView.hidden = false;
    galleryView.hidden = true;
    tableViewButton.classList.add("active");
    galleryViewButton.classList.remove("active");
}

async function showGalleryView() {
    stopTrailerPlayback();
    currentView = "gallery";
    tableView.hidden = true;
    galleryView.hidden = false;
    tableViewButton.classList.remove("active");
    galleryViewButton.classList.add("active");

    if (galleryMovies.length === 0) {
        await loadNextGalleryPage();
    }
}

async function refreshPage() {
    await loadLocale();
    await loadMovies();
}

async function resetContentAndReload() {
    stopTrailerPlayback();
    currentPage = 1;
    expandedTableIndexes = [];
    expandedGalleryIndexes = [];
    await loadMovies();
    await resetGallery();
}

async function reloadCurrentData() {
    stopTrailerPlayback();
    await loadMovies();

    if (galleryPage > 0) {
        await reloadGalleryKeepingScroll();
    }
}

languageSelect.addEventListener("change", async function () {
    stopTrailerPlayback();
    currentPage = 1;
    expandedTableIndexes = [];
    expandedGalleryIndexes = [];
    await loadLocale();
    await loadMovies();
    await resetGallery();
});

seedInput.addEventListener("input", async function () {
    await resetContentAndReload();
});

likesInput.addEventListener("input", async function () {
    await reloadCurrentData();
});

reviewsInput.addEventListener("input", async function () {
    await reloadCurrentData();
});

randomSeedButton.addEventListener("click", async function () {
    seedInput.value = createRandomSeed();
    await resetContentAndReload();
});

previousPageButton.addEventListener("click", async function () {
    if (currentPage > 1) {
        stopTrailerPlayback();
        currentPage = currentPage - 1;
        expandedTableIndexes = [];
        await loadMovies();
    }
});

nextPageButton.addEventListener("click", async function () {
    stopTrailerPlayback();
    currentPage = currentPage + 1;
    expandedTableIndexes = [];
    await loadMovies();
});

tableViewButton.addEventListener("click", function () {
    showTableView();
});

galleryViewButton.addEventListener("click", async function () {
    await showGalleryView();
});

const galleryObserver = new IntersectionObserver(async function (entries) {
    if (entries[0].isIntersecting && currentView === "gallery" && !isReloadingGallery) {
        await loadNextGalleryPage();
    }
}, {
    rootMargin: "200px"
});

galleryObserver.observe(gallerySentinel);

async function startPage() {
    seedInput.value = createRandomSeed();
    await loadLanguageNames();
    await refreshPage();
}

startPage();
