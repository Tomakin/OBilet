(() => {
    const originInput = document.getElementById("origin-input");
    const destinationInput = document.getElementById("destination-input");
    const originIdInput = document.getElementById("origin-id");
    const destinationIdInput = document.getElementById("destination-id");
    const originSuggestions = document.getElementById("origin-suggestions");
    const destinationSuggestions = document.getElementById("destination-suggestions");
    const departureInput = document.getElementById("departure-date");
    const swapButton = document.getElementById("swap-button");
    const todayButton = document.getElementById("today-button");
    const tomorrowButton = document.getElementById("tomorrow-button");
    const form = document.getElementById("search-form");
    const validationMessage = document.getElementById("validation-message");

    if (!form) {
        return;
    }

    const initialLocations = parseJson("initial-locations") || [];
    const defaults = parseJson("default-values") || {};

    const today = new Date();
    const todayString = formatDate(today);

    function parseJson(id) {
        const el = document.getElementById(id);
        if (!el) {
            return null;
        }
        try {
            return JSON.parse(el.textContent || "null");
        } catch {
            return null;
        }
    }

    function formatDate(date) {
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, "0");
        const day = String(date.getDate()).padStart(2, "0");
        return `${year}-${month}-${day}`;
    }

    function setSelection(type, item) {
        if (!item) {
            return;
        }
        if (type === "origin") {
            originIdInput.value = item.id;
            originInput.value = item.name;
        } else {
            destinationIdInput.value = item.id;
            destinationInput.value = item.name;
        }
    }

    function showSuggestions(container, items, onSelect) {
        container.innerHTML = "";
        items.forEach((item) => {
            const button = document.createElement("button");
            button.type = "button";
            button.textContent = item.name;
            button.addEventListener("click", () => {
                onSelect(item);
                container.classList.remove("open");
            });
            container.appendChild(button);
        });
        container.classList.toggle("open", items.length > 0);
    }

    function hideSuggestions(container) {
        container.classList.remove("open");
    }

    let originTimer = null;
    let destinationTimer = null;

    function fetchLocations(keyword, callback) {
        fetch(`/api/locations?search=${encodeURIComponent(keyword)}`)
            .then((response) => response.json())
            .then((data) => callback(Array.isArray(data) ? data : []))
            .catch(() => callback([]));
    }

    originInput.addEventListener("input", () => {
        clearTimeout(originTimer);
        const keyword = originInput.value.trim();
        if (keyword.length < 2) {
            hideSuggestions(originSuggestions);
            return;
        }
        originTimer = setTimeout(() => {
            fetchLocations(keyword, (items) => {
                showSuggestions(originSuggestions, items, (item) => setSelection("origin", item));
            });
        }, 250);
    });

    destinationInput.addEventListener("input", () => {
        clearTimeout(destinationTimer);
        const keyword = destinationInput.value.trim();
        if (keyword.length < 2) {
            hideSuggestions(destinationSuggestions);
            return;
        }
        destinationTimer = setTimeout(() => {
            fetchLocations(keyword, (items) => {
                showSuggestions(destinationSuggestions, items, (item) => setSelection("destination", item));
            });
        }, 250);
    });

    document.addEventListener("click", (event) => {
        if (!originSuggestions.contains(event.target) && event.target !== originInput) {
            hideSuggestions(originSuggestions);
        }
        if (!destinationSuggestions.contains(event.target) && event.target !== destinationInput) {
            hideSuggestions(destinationSuggestions);
        }
    });

    swapButton.addEventListener("click", () => {
        const tempId = originIdInput.value;
        const tempName = originInput.value;
        originIdInput.value = destinationIdInput.value;
        originInput.value = destinationInput.value;
        destinationIdInput.value = tempId;
        destinationInput.value = tempName;
    });

    todayButton.addEventListener("click", () => {
        departureInput.value = todayString;
    });

    tomorrowButton.addEventListener("click", () => {
        const tomorrow = new Date();
        tomorrow.setDate(today.getDate() + 1);
        departureInput.value = formatDate(tomorrow);
    });

    function isValidDate(value) {
        if (!value) {
            return false;
        }
        return value >= todayString;
    }

    function setValidationMessage(message) {
        validationMessage.textContent = message || "";
    }

    function loadFromStorage() {
        const storedOriginId = localStorage.getItem("lastOriginId");
        const storedOriginName = localStorage.getItem("lastOriginName");
        const storedDestinationId = localStorage.getItem("lastDestinationId");
        const storedDestinationName = localStorage.getItem("lastDestinationName");
        const storedDate = localStorage.getItem("lastDepartureDate");

        if (!storedOriginId || !storedDestinationId || !storedDate) {
            return false;
        }

        if (storedOriginId === storedDestinationId || !isValidDate(storedDate)) {
            return false;
        }

        const originMatch = initialLocations.find((item) => String(item.id) === storedOriginId);
        const destinationMatch = initialLocations.find((item) => String(item.id) === storedDestinationId);
        if (!originMatch || !destinationMatch) {
            return false;
        }

        originIdInput.value = storedOriginId;
        destinationIdInput.value = storedDestinationId;
        originInput.value = storedOriginName || originMatch.name || originInput.value;
        destinationInput.value = storedDestinationName || destinationMatch.name || destinationInput.value;
        departureInput.value = storedDate;
        return true;
    }

    function applyDefaults() {
        originIdInput.value = defaults.defaultOriginId || originIdInput.value;
        destinationIdInput.value = defaults.defaultDestinationId || destinationIdInput.value;
        originInput.value = defaults.defaultOriginName || originInput.value;
        destinationInput.value = defaults.defaultDestinationName || destinationInput.value;
        departureInput.value = defaults.defaultDepartureDate || departureInput.value;
    }

    if (!loadFromStorage()) {
        applyDefaults();
    }

    form.addEventListener("submit", (event) => {
        event.preventDefault();
        setValidationMessage("");

        const originId = originIdInput.value;
        const destinationId = destinationIdInput.value;
        const date = departureInput.value;

        if (!originId || !destinationId) {
            setValidationMessage("Kalkış ve varış noktalarını seçin.");
            return;
        }

        if (originId === destinationId) {
            setValidationMessage("Kalkış ve varış noktaları aynı olamaz.");
            return;
        }

        if (!isValidDate(date)) {
            setValidationMessage("Tarih bugünden önce olamaz.");
            return;
        }

        localStorage.setItem("lastOriginId", originId);
        localStorage.setItem("lastOriginName", originInput.value);
        localStorage.setItem("lastDestinationId", destinationId);
        localStorage.setItem("lastDestinationName", destinationInput.value);
        localStorage.setItem("lastDepartureDate", date);

        const query = new URLSearchParams({
            originId,
            destinationId,
            date
        });
        window.location.href = `/journeys?${query.toString()}`;
    });
})();
