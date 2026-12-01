const searchInput = document.getElementById("searchInput");
const searchButton = document.getElementById("searchButton");

const skeleton = document.getElementById("skeleton");
const searchResults = document.getElementById("searchResults");
const status = document.getElementById("status");

// Check required HTML elements
if (!searchInput || !searchButton || !skeleton || !searchResults || !status) {
    console.error("Missing HTML elements. Check index.html IDs.");
} else {

    searchButton.addEventListener("click", search);

    searchInput.addEventListener("keydown", function (event) {
        if (event.key === "Enter") {
            search();
        }
    });

    async function search() {

        const query = searchInput.value.trim();

        if (!query) {
            status.textContent = "Please enter a search query.";
            skeleton.classList.add("hidden");
            searchResults.innerHTML = "";
            return;
        }

        status.textContent = "";
        searchResults.innerHTML = "";

        // Show skeleton
        skeleton.classList.remove("hidden");
        searchButton.disabled = true;

        const startTime = Date.now();

        try {

            const response = await fetch(
                `/api/search?q=${encodeURIComponent(query)}`
            );

            if (!response.ok) {

                if (response.status === 400) {
                    throw new Error(
                        "ComFind only supports computer hardware and peripheral searches."
                    );
                }

                throw new Error(`HTTP Error: ${response.status}`);
            }

            const data = await response.json();

            if (!data.results || !Array.isArray(data.results)) {
                throw new Error("Invalid API response format.");
            }

            status.textContent = `${data.results.length} result(s) found.`;

            displayResults(data.results, query);

        } catch (error) {

            status.textContent = error.message.includes("hardware")
                ? error.message
                : "Unable to perform search. Please try again.";

            searchResults.innerHTML = "";

            console.error("Search Error:", error);

        } finally {

            // Minimum skeleton display time: 700ms
            const elapsedTime = Date.now() - startTime;
            const remainingTime = Math.max(0, 700 - elapsedTime);

            await new Promise(resolve => setTimeout(resolve, remainingTime));

            skeleton.classList.add("hidden");
            searchButton.disabled = false;
        }
    }

    // Display search results
    function displayResults(results, query) {

        searchResults.innerHTML = "";

        if (results.length === 0) {
            searchResults.innerHTML = "<p>No results found.</p>";
            return;
        }

        results.forEach(result => {

            const resultElement = document.createElement("div");
            resultElement.className = "result";

            const title = result.title || "";
            const url = result.url || "#";

            resultElement.innerHTML = `
                <h2>${escapeHtml(title)}</h2>

                <a href="${escapeHtml(url)}"
                   target="_blank"
                   rel="noopener noreferrer">
                    ${escapeHtml(url)}
                </a>

                <p>${escapeHtml(result.snippet || "")}</p>
            `;

            const link = resultElement.querySelector("a");

            // Save website when clicked
            link.addEventListener("click", function () {

                if (url === "#") return;

                const historyData = {
                    query: query,
                    websiteTitle: title,
                    websiteUrl: url
                };

                fetch("/api/search/history", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify(historyData),
                    keepalive: true
                }).catch(error => {
                    console.error("History Save Error:", error);
                });

            });

            searchResults.appendChild(resultElement);

        });
    }

    // Prevent HTML injection
    function escapeHtml(value) {

        const div = document.createElement("div");

        div.textContent = String(value);

        return div.innerHTML;
    }
}
