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

let currentUi = {};
let currentPage = 1;
let currentView = "table";
let tableMovies = [];
let galleryMovies = [];
let galleryPage = 0;
let galleryScroll = null;
let galleryReloadId = 0;
const expandedTableIndexes = new Set();
const expandedGalleryIndexes = new Set();

function createElement(tag, properties) {
    return Object.assign(document.createElement(tag), properties);
}

function createText(tag, text) {
    return createElement(tag, { textContent: text });
}

function createFreezeImage(movie, className) {
    return createElement("img", { className: className, src: movie.freezeFrameUrl, alt: movie.title });
}

function toggleExpanded(expandedIndexes, index) {
    stopTrailerPlayback();
    if (expandedIndexes.has(index)) {
        expandedIndexes.delete(index);
    } else {
        expandedIndexes.add(index);
    }
}

function createRandomSeed() {
    return String(Math.floor(Math.random() * 2 ** 48));
}

function clampAverage(input) {
    const value = Math.min(Math.max(Number(input.value) || 0, 0), 10);
    input.value = value;
    return value;
}

async function fetchJson(url) {
    const response = await fetch(url);
    return response.json();
}

function buildMoviesUrl(page) {
    const params = new URLSearchParams({
        locale: languageSelect.value,
        seed: seedInput.value,
        page: page,
        likes: clampAverage(likesInput),
        reviews: clampAverage(reviewsInput)
    });
    return `/api/movies?${params}`;
}

function fetchMovies(page) {
    return fetchJson(buildMoviesUrl(page));
}

async function loadLanguageNames() {
    const names = await fetchJson("/api/languages");
    const selectedLocale = languageSelect.value;

    languageSelect.replaceChildren();
    for (const [code, name] of Object.entries(names)) {
        languageSelect.add(new Option(name, code));
    }

    languageSelect.value = selectedLocale;
}

async function loadLocale() {
    const localeData = await fetchJson(`/api/locale?locale=${encodeURIComponent(languageSelect.value)}`);
    currentUi = localeData.ui;
    document.documentElement.lang = languageSelect.value;

    for (const element of document.querySelectorAll("[data-i18n]")) {
        element.textContent = currentUi[element.dataset.i18n];
    }
}

function createMovieDetails(movie) {
    const details = createElement("div", { className: "movie-details" });
    const reviewsList = document.createElement("ul");

    for (const review of movie.reviews) {
        reviewsList.append(createText("li", review));
    }

    details.append(
        createTrailerBlock(movie),
        createText("p", `${currentUi.likesCount}: ${movie.likes}`),
        createText("p", `${currentUi.reviewsCount}: ${movie.reviews.length}`),
        reviewsList
    );
    return details;
}

async function loadMovies() {
    tableMovies = await fetchMovies(currentPage);
    renderTable();
    pageLabel.textContent = `${currentUi.page} ${currentPage}`;
    previousPageButton.disabled = currentPage === 1;
}

function renderTable() {
    movieTableBody.replaceChildren();

    for (const movie of tableMovies) {
        movieTableBody.append(createTableRow(movie));
        if (expandedTableIndexes.has(movie.index)) {
            movieTableBody.append(createTableDetailsRow(movie));
        }
    }
}

function createTableRow(movie) {
    const row = createElement("tr", { className: "movie-row" });
    const values = [movie.index, movie.title, movie.actors.join(", "), movie.year, movie.genre];

    for (const value of values) {
        row.insertCell().textContent = value;
    }

    row.addEventListener("click", () => {
        toggleExpanded(expandedTableIndexes, movie.index);
        renderTable();
    });
    return row;
}

function createTableDetailsRow(movie) {
    const row = createElement("tr", { className: "movie-details-row" });
    const cell = row.insertCell();
    cell.colSpan = 5;
    cell.append(createMovieDetails(movie));
    return row;
}

function goToPage(page) {
    stopTrailerPlayback();
    currentPage = page;
    expandedTableIndexes.clear();
    loadMovies();
}

function createGalleryCard(movie) {
    const card = createElement("article", { className: "movie-card" });
    card.append(
        createFreezeImage(movie, "gallery-freeze"),
        createText("p", `${currentUi.index} ${movie.index}`),
        createText("h2", movie.title),
        createText("p", `${currentUi.actors}: ${movie.actors.join(", ")}`),
        createText("p", `${currentUi.year}: ${movie.year}`),
        createText("p", `${currentUi.genre}: ${movie.genre}`)
    );

    if (expandedGalleryIndexes.has(movie.index)) {
        card.append(createMovieDetails(movie));
    }

    card.addEventListener("click", () => {
        toggleExpanded(expandedGalleryIndexes, movie.index);
        renderGallery();
    });
    return card;
}

function appendGalleryCards(movies) {
    for (const movie of movies) {
        movieGallery.append(createGalleryCard(movie));
    }
}

function renderGallery() {
    movieGallery.replaceChildren();
    appendGalleryCards(galleryMovies);
}

function startGalleryScroll() {
    galleryScroll = new InfiniteScroll(movieGallery, {
        path: () => buildMoviesUrl(galleryPage + 1),
        responseBody: "json",
        checkLastPage: false,
        history: false,
        scrollThreshold: 200
    });

    galleryScroll.on("load", movies => {
        galleryPage++;
        galleryMovies.push(...movies);
        appendGalleryCards(movies);
        updateGalleryScroll();
    });

    updateGalleryScroll();
}

function updateGalleryScroll() {
    if (currentView === "gallery") {
        galleryScroll.enableScrollWatch();
        galleryScroll.onPageScroll();
    } else {
        galleryScroll.disableScrollWatch();
    }
}

function stopGalleryScroll() {
    galleryReloadId++;
    if (galleryScroll) {
        galleryScroll.destroy();
        galleryScroll = null;
    }
}

function resetGallery() {
    stopGalleryScroll();
    galleryPage = 0;
    galleryMovies = [];
    movieGallery.replaceChildren();
    window.scrollTo(0, 0);

    if (currentView === "gallery") {
        startGalleryScroll();
    }
}

async function reloadGalleryKeepingScroll() {
    const scrollPosition = window.scrollY;
    stopGalleryScroll();
    const reloadId = galleryReloadId;

    const requests = [];
    for (let page = 1; page <= galleryPage; page++) {
        requests.push(fetchMovies(page));
    }

    const pages = await Promise.all(requests);
    if (reloadId !== galleryReloadId) {
        return;
    }

    galleryMovies = pages.flat();
    renderGallery();
    window.scrollTo(0, scrollPosition);
    startGalleryScroll();
}

function showView(view) {
    stopTrailerPlayback();
    currentView = view;
    const isGallery = view === "gallery";

    tableView.hidden = isGallery;
    galleryView.hidden = !isGallery;
    tableViewButton.classList.toggle("active", !isGallery);
    galleryViewButton.classList.toggle("active", isGallery);

    if (galleryScroll) {
        updateGalleryScroll();
    } else if (isGallery && galleryPage === 0) {
        startGalleryScroll();
    }
}

async function resetContentAndReload() {
    stopTrailerPlayback();
    currentPage = 1;
    expandedTableIndexes.clear();
    expandedGalleryIndexes.clear();
    stopGalleryScroll();
    await loadMovies();
    resetGallery();
}

async function reloadCurrentData() {
    stopTrailerPlayback();
    await loadMovies();

    if (galleryScroll || galleryPage > 0) {
        await reloadGalleryKeepingScroll();
    }
}

languageSelect.addEventListener("change", async () => {
    await loadLocale();
    await resetContentAndReload();
});

seedInput.addEventListener("input", resetContentAndReload);
likesInput.addEventListener("input", reloadCurrentData);
reviewsInput.addEventListener("input", reloadCurrentData);

randomSeedButton.addEventListener("click", () => {
    seedInput.value = createRandomSeed();
    resetContentAndReload();
});

previousPageButton.addEventListener("click", () => goToPage(currentPage - 1));
nextPageButton.addEventListener("click", () => goToPage(currentPage + 1));
tableViewButton.addEventListener("click", () => showView("table"));
galleryViewButton.addEventListener("click", () => showView("gallery"));

async function startPage() {
    seedInput.value = createRandomSeed();
    await loadLanguageNames();
    await loadLocale();
    await loadMovies();
}

startPage();
