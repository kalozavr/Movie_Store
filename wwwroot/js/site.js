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
    document.getElementById("likesHeader").textContent = currentUi.likesCount;
    document.getElementById("reviewsHeader").textContent = currentUi.reviewsCount;
    previousPageButton.textContent = currentUi.previous;
    nextPageButton.textContent = currentUi.next;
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

        const likesCell = document.createElement("td");
        likesCell.textContent = movie.likes;
        row.appendChild(likesCell);

        const reviewsCell = document.createElement("td");
        reviewsCell.textContent = movie.reviews.length;
        row.appendChild(reviewsCell);

        movieTableBody.appendChild(row);
    }
}

function renderGallery() {
    movieGallery.innerHTML = "";

    for (let i = 0; i < galleryMovies.length; i++) {
        const movie = galleryMovies[i];
        const card = document.createElement("article");
        card.className = "movie-card";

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

        const likesText = document.createElement("p");
        likesText.textContent = currentUi.likesCount + ": " + movie.likes;
        card.appendChild(likesText);

        const reviewsText = document.createElement("p");
        reviewsText.textContent = currentUi.reviewsCount + ": " + movie.reviews.length;
        card.appendChild(reviewsText);

        movieGallery.appendChild(card);
    }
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
    currentView = "table";
    tableView.hidden = false;
    galleryView.hidden = true;
    tableViewButton.classList.add("active");
    galleryViewButton.classList.remove("active");
}

async function showGalleryView() {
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
    currentPage = 1;
    await loadMovies();
    await resetGallery();
}

async function reloadCurrentData() {
    await loadMovies();

    if (galleryPage > 0) {
        await reloadGalleryKeepingScroll();
    }
}

languageSelect.addEventListener("change", async function () {
    currentPage = 1;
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
        currentPage = currentPage - 1;
        await loadMovies();
    }
});

nextPageButton.addEventListener("click", async function () {
    currentPage = currentPage + 1;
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
