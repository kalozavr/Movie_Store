const languageSelect = document.getElementById("languageSelect");
const seedInput = document.getElementById("seedInput");
const randomSeedButton = document.getElementById("randomSeedButton");
const likesInput = document.getElementById("likesInput");
const reviewsInput = document.getElementById("reviewsInput");
const movieTableBody = document.getElementById("movieTableBody");
const pageLabel = document.getElementById("pageLabel");
const previousPageButton = document.getElementById("previousPageButton");
const nextPageButton = document.getElementById("nextPageButton");

let currentUi = null;
let currentPage = 1;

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
    document.getElementById("tableViewButton").textContent = currentUi.table;
    document.getElementById("galleryViewButton").textContent = currentUi.gallery;
    document.getElementById("indexHeader").textContent = currentUi.index;
    document.getElementById("titleHeader").textContent = currentUi.title;
    document.getElementById("actorsHeader").textContent = currentUi.actors;
    document.getElementById("yearHeader").textContent = currentUi.year;
    document.getElementById("genreHeader").textContent = currentUi.genre;
    previousPageButton.textContent = currentUi.previous;
    nextPageButton.textContent = currentUi.next;
    updatePaginationControls();

    if (languageSelect.value === "ru-RU") {
        document.documentElement.lang = "ru";
    } else {
        document.documentElement.lang = "en";
    }
}

function updatePaginationControls() {
    if (currentUi != null) {
        pageLabel.textContent = currentUi.page + " " + currentPage;
    }

    previousPageButton.disabled = currentPage === 1;
}

async function loadMovies() {
    const localeCode = languageSelect.value;
    const seedText = seedInput.value;
    clampAverage(likesInput);
    clampAverage(reviewsInput);

    const url = "/api/movies?locale=" + encodeURIComponent(localeCode)
        + "&seed=" + encodeURIComponent(seedText)
        + "&page=" + currentPage;
    const response = await fetch(url);
    const movies = await response.json();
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

        movieTableBody.appendChild(row);
    }
}

async function refreshPage() {
    await loadLocale();
    await loadMovies();
}

async function resetToFirstPageAndReload() {
    currentPage = 1;
    await loadMovies();
}

languageSelect.addEventListener("change", async function () {
    currentPage = 1;
    await refreshPage();
});

seedInput.addEventListener("input", async function () {
    await resetToFirstPageAndReload();
});

likesInput.addEventListener("input", async function () {
    await loadMovies();
});

reviewsInput.addEventListener("input", async function () {
    await loadMovies();
});

randomSeedButton.addEventListener("click", async function () {
    seedInput.value = createRandomSeed();
    await resetToFirstPageAndReload();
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

async function startPage() {
    seedInput.value = createRandomSeed();
    await loadLanguageNames();
    await refreshPage();
}

startPage();
