
const historyContainer = document.getElementById("historyContainer");
const historyStatus = document.getElementById("historyStatus");
const historySkeleton = document.getElementById("historySkeleton");
const clearAllButton = document.getElementById("clearAllButton");

// SKELETON LOADING
function showSkeleton() {
    historySkeleton.style.display = "block";
    historyContainer.style.display = "none";
}

function hideSkeleton() {
    historySkeleton.style.display = "none";
    historyContainer.style.display = "block";
}

// LOAD SEARCH HISTORY
async function loadHistory() {
    const startTime = Date.now();

    showSkeleton();

    try {
        const response = await fetch("/api/search/history");

        if (!response.ok) {
            throw new Error(`HTTP Error: ${response.status}`);
        }

        const history = await response.json();

        historyContainer.innerHTML = "";

        if (history.length === 0) {
            historyStatus.textContent = "No search history yet.";
            clearAllButton.style.display = "none";
            return;
        }

        historyStatus.textContent =
            `${history.length} visited website(s) found.`;

        clearAllButton.style.display = "block";

        history.forEach(item => {

            // Main card
            const historyItem = document.createElement("div");
            historyItem.className = "history-item";

            // Search query
            const query = document.createElement("h3");
            query.className = "history-query";
            query.textContent = `Search: ${item.query}`;

            // Website label
            const websiteLabel = document.createElement("p");
            websiteLabel.className = "history-label";
            websiteLabel.textContent = "Visited website";

            // Website title
            const title = document.createElement("h4");
            title.className = "history-title";
            title.textContent =
                item.websiteTitle || "Untitled Website";

            historyItem.appendChild(query);
            historyItem.appendChild(websiteLabel);
            historyItem.appendChild(title);

            // Website URL
            if (item.websiteUrl) {
                const link = document.createElement("a");

                link.className = "history-link";
                link.href = item.websiteUrl;
                link.textContent = item.websiteUrl;
                link.target = "_blank";
                link.rel = "noopener noreferrer";

                historyItem.appendChild(link);
            }

            // Date and time
            const date = document.createElement("p");
            date.className = "history-date";

            date.textContent = new Date(item.searchedAt).toLocaleString(
                "en-PH",
                {
                    timeZone: "Asia/Manila",
                    dateStyle: "medium",
                    timeStyle: "short"
                }
            );

            historyItem.appendChild(date);

            // Individual Delete button
            const deleteButton = document.createElement("button");
            deleteButton.className = "delete-history-btn";
            deleteButton.textContent = "Delete";

            deleteButton.addEventListener("click", () => {
                deleteHistory(item.id, deleteButton);
            });

            historyItem.appendChild(deleteButton);

            historyContainer.appendChild(historyItem);
        });

    } catch (error) {
        historyContainer.innerHTML = "";

        historyStatus.textContent =
            "Unable to load search history.";

        clearAllButton.style.display = "none";

        console.error("History Error:", error);

    } finally {
        // Minimum skeleton display time: 700ms
        const elapsedTime = Date.now() - startTime;
        const remainingTime = Math.max(0, 700 - elapsedTime);

        await new Promise(resolve =>
            setTimeout(resolve, remainingTime)
        );

        hideSkeleton();
    }
}

// DELETE ONE HISTORY ENTRY
async function deleteHistory(id, button) {

    const confirmed = confirm(
        "Are you sure you want to delete this history entry?"
    );

    if (!confirmed) return;

    try {
        button.disabled = true;
        button.textContent = "Deleting...";

        const response = await fetch(
            `/api/search/history/${id}`,
            {
                method: "DELETE"
            }
        );

        if (!response.ok) {
            throw new Error("Failed to delete history.");
        }

        await loadHistory();

    } catch (error) {
        alert("Unable to delete history.");
        console.error("Delete Error:", error);

        button.disabled = false;
        button.textContent = "Delete";
    }
}

// CLEAR ALL HISTORY
clearAllButton.addEventListener("click", async () => {

    const confirmed = confirm(
        "Are you sure you want to delete ALL search history?"
    );

    if (!confirmed) return;

    try {
        clearAllButton.disabled = true;
        clearAllButton.textContent = "Clearing...";

        const response = await fetch("/api/search/history", {
            method: "DELETE"
        });

        if (!response.ok) {
            throw new Error("Failed to clear history.");
        }

        await loadHistory();

    } catch (error) {
        alert("Unable to clear history.");
        console.error("Clear All Error:", error);

    } finally {
        clearAllButton.disabled = false;
        clearAllButton.textContent = "Clear All";
    }
});

// INITIAL LOAD
loadHistory();
