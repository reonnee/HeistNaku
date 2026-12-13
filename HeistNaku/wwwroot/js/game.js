
import {
    createCountdown,
    formatTime
} from "./timer.js";

import {
    renderNetwork
} from "./network.js";

import {
    renderPuzzle,
    tickPuzzle,
    isPuzzleRevealing
} from "./puzzle.js";

const root = document.getElementById("heistGame");

const svg = document.getElementById("network");

const timerElement = document.getElementById("timer");

const scoreElement = document.getElementById("score");

const puzzleOverlay =
    document.getElementById("puzzleOverlay");

const gameOverOverlay =
    document.getElementById("gameOverOverlay");

const answerForm =
    document.getElementById("answerForm");

const answerInput =
    document.getElementById("puzzleAnswer");

const answerButton =
    document.getElementById("answerButton");

const syncButton =
    document.getElementById("syncButton");

const movementButtons = [
    ...root.querySelectorAll("[data-direction]")
];

const token = document.querySelector(
    '#gameToken input[name="__RequestVerificationToken"]'
).value;

// GAME STATE

let state = null;

let busy = false;

let needsSync = false;

let nextFinishAttempt = 0;

// DIRECTION MAPPING

const directions = {

    up: { x: 0, y: -1 },

    down: { x: 0, y: 1 },

    left: { x: -1, y: 0 },

    right: { x: 1, y: 0 }
};

const keyboard = {

    w: "up",

    arrowup: "up",

    s: "down",

    arrowdown: "down",

    a: "left",

    arrowleft: "left",

    d: "right",

    arrowright: "right"
};

// COUNTDOWN

const countdown = createCountdown(remaining => {

    if (tickPuzzle()) {

        updateControls();

        if (!answerInput.disabled) {

            answerInput.focus();
        }
    }

    timerElement.textContent =
        formatTime(remaining);

    timerElement.classList.toggle(
        "timer-danger",
        remaining <= 5000
    );

    if (
        state &&
        !state.isFinalized &&
        remaining <= 0 &&
        !busy &&
        !needsSync &&
        performance.now() >= nextFinishAttempt
    ) {

        nextFinishAttempt =
            performance.now() + 1000;

        sendAction("finish");
    }
});

// SYSTEM LOG

function log(message, type = "info") {

    const container =
        document.getElementById("logMessages");

    const entry = document.createElement("div");

    entry.className = `log-entry log-${type}`;

    const time = new Date().toLocaleTimeString();

    entry.textContent = `[${time}] ${message}`;

    container.prepend(entry);

    // Keep only the latest eight messages.

    while (container.children.length > 8) {

        container.lastElementChild.remove();
    }
}

// UPDATE CONTROL AVAILABILITY

function updateControls() {

    const movementDisabled =

        !state ||
        busy ||
        needsSync ||
        state.isOver ||
        Boolean(state.puzzleQuestion);

    for (const button of movementButtons) {

        button.disabled = movementDisabled;
    }

    answerButton.disabled =

        !state ||
        busy ||
        needsSync ||
        state.isOver ||
        !state.puzzleQuestion ||
        isPuzzleRevealing();

    answerInput.disabled =
        answerButton.disabled;

    syncButton.disabled = busy;

    const status =
        document.getElementById("connectionStatus");

    status.textContent = needsSync
        ? "SYNC REQUIRED"
        : busy
            ? "PROCESSING"
            : state?.isOver
                ? "DISCONNECTED"
                : state
                    ? "CONNECTED"
                    : "CONNECTING";
}

// APPLY SERVER GAME STATE

function applyState(nextState) {

    const previous = state;

    state = nextState;

    scoreElement.textContent = String(
        state.score
    ).padStart(3, "0");

    document.getElementById(
        "puzzlesSolved"
    ).textContent = String(
        state.puzzlesSolved
    ).padStart(3, "0");

    const current = state.nodes.find(

        node => node.id === state.currentNodeId
    );

    document.getElementById(
        "coordinates"
    ).textContent = current

            ? `POSITION: (${current.x}, ${current.y})`

            : "POSITION: --";

    // Draw the current maze.

    renderNetwork(svg, state, moveTo);

    // Synchronize countdown with C#.

    countdown.sync(

        state.remainingMilliseconds,

        !state.isFinalized
    );

    // PUZZLE DISPLAY

    const hasPuzzle =

        !state.isOver &&
        Boolean(state.puzzleQuestion);

    puzzleOverlay.hidden = !hasPuzzle;

    renderPuzzle(state);

    if (hasPuzzle) {

        const isNewPuzzle =

            !previous ||
            previous.currentNodeId !== state.currentNodeId ||
            previous.puzzleQuestion !== state.puzzleQuestion ||
            previous.puzzleType !== state.puzzleType;

        if (isNewPuzzle) {

            answerInput.value = "";

            if (!isPuzzleRevealing()) {

                requestAnimationFrame(() => {

                    if (!answerInput.disabled) {

                        answerInput.focus();
                    }
                });
            }
        }
    }

    // GAME OVER DISPLAY

    gameOverOverlay.hidden = !state.isOver;

    if (state.isOver) {

        timerElement.textContent = "00:00";

        document.getElementById(
            "finalScore"
        ).textContent = String(
            state.score
        ).padStart(3, "0");

        document.getElementById(
            "finalBonus"
        ).textContent = state.bonusNodesVisited;

        document.getElementById(
            "finalPenalty"
        ).textContent = state.penaltyNodesVisited;

        document.getElementById(
            "finalPuzzles"
        ).textContent = state.puzzlesSolved;

        document.getElementById(
            "saveStatus"
        ).textContent = state.isFinalized

                ? "GAME RECORD SAVED"

                : "FINALIZING GAME...";

        if (state.isFinalized) {

            countdown.stop();
        }

        if (!previous?.isOver) {

            log("Security trace completed.", "danger");
        }
    }

    updateControls();
}

// HTTP RESPONSE PROCESSING

async function readResponse(response) {

    // Identity may redirect expired sessions to login.

    if (response.redirected) {

        window.location.assign(response.url);

        throw new Error("Session redirected.");
    }

    const contentType =
        response.headers.get("content-type") || "";

    if (!contentType.includes("application/json")) {

        throw new Error(
            `Unexpected server response: ${response.status}`
        );
    }

    const data = await response.json();

    if (!data.state) {

        throw new Error(
            data.message || "Invalid server response."
        );
    }

    return data;
}

// RETRIEVE INITIAL OR UPDATED STATE

async function loadState() {

    if (busy)
        return;

    busy = true;

    updateControls();

    try {

        const response = await fetch(

            root.dataset.stateUrl,

            {
                cache: "no-store",
                credentials: "same-origin"
            }
        );

        const data = await readResponse(response);

        const firstLoad = state === null;

        needsSync = false;

        applyState(data.state);

        log(

            firstLoad

                ? "Network connection established."

                : "Game state synchronized.",

            "success"
        );

    } catch (error) {

        needsSync = true;

        log(
            "Connection failed. Press SYNC to retry.",
            "danger"
        );

        console.error(error);

    } finally {

        busy = false;

        updateControls();
    }
}

// SEND GAME ACTION TO C#

async function sendAction(action, fields = {}) {

    if (busy || needsSync || !state)
        return;

    busy = true;

    updateControls();

    const previous = state;

    try {

        const body = new URLSearchParams({

            id: String(state.id),

            __RequestVerificationToken: token,

            ...fields
        });

        const response = await fetch(

            root.dataset[`${action}Url`],

            {

                method: "POST",

                credentials: "same-origin",

                body
            }
        );

        const data = await readResponse(response);

        applyState(data.state);

        if (data.message) {

            log(data.message, "warning");

        } else {

            reportAction(previous, state, action);
        }

    } catch (error) {

        needsSync = true;

        log(
            "Request interrupted. Press SYNC before continuing.",
            "danger"
        );

        console.error(error);

    } finally {

        busy = false;

        updateControls();
    }
}

// GENERATE GAMEPLAY NOTIFICATIONS

function reportAction(previous, current, action) {

    if (action === "move") {

        if (
            current.penaltyNodesVisited >
            previous.penaltyNodesVisited
        ) {

            log(
                "Security node encountered. -5 seconds.",
                "danger"
            );

        } else if (
            current.bonusNodesVisited >
            previous.bonusNodesVisited
        ) {

            log(
                "Bonus access point detected.",
                "warning"
            );

        } else if (
            current.currentNodeId !==
            previous.currentNodeId
        ) {

            log("Connection established.", "success");
        }
    }

    if (
        action === "answer" &&
        previous.puzzleQuestion &&
        !current.puzzleQuestion &&
        !current.isOver
    ) {

        if (
            current.puzzlesSolved >
            previous.puzzlesSolved
        ) {

            log(
                "Access granted. +10 seconds.",
                "success"
            );

        } else {

            log(
                "Incorrect answer. No time reward.",
                "danger"
            );
        }
    }

    if (
        action === "finish" &&
        current.isFinalized &&
        !previous.isFinalized
    ) {

        log("Game snapshot saved.", "success");
    }
}

// DIRECT NODE MOVEMENT

function moveTo(nodeId) {

    if (
        !state ||
        busy ||
        needsSync ||
        state.isOver ||
        state.puzzleQuestion
    ) {
        return;
    }

    if (!state.availableNodeIds.includes(nodeId)) {

        log("Access blocked.", "warning");

        return;
    }

    sendAction("move", {

        nodeId,

        currentNodeId: state.currentNodeId
    });
}

// DIRECTIONAL MOVEMENT

function movePlayer(direction) {

    if (
        !state ||
        busy ||
        needsSync ||
        state.isOver ||
        state.puzzleQuestion
    ) {
        return;
    }

    const offset = directions[direction];

    if (!offset)
        return;

    const current = state.nodes.find(

        node => node.id === state.currentNodeId
    );

    if (!current)
        return;

    const targetX = current.x + offset.x;

    const targetY = current.y + offset.y;

    const target = state.nodes.find(

        node =>

            node.x === targetX &&

            node.y === targetY
    );

    if (
        !target ||
        !state.availableNodeIds.includes(target.id)
    ) {

        log(
            "Access blocked. No connection in that direction.",
            "warning"
        );

        return;
    }

    moveTo(target.id);
}

// KEYBOARD INPUT

document.addEventListener("keydown", event => {

    if (
        event.ctrlKey ||
        event.altKey ||
        event.metaKey
    ) {
        return;
    }

    // Do not intercept typing inside puzzle inputs.

    if (
        event.target instanceof HTMLElement &&
        (
            event.target.matches(
                "input, textarea, select"
            ) ||
            event.target.isContentEditable
        )
    ) {
        return;
    }

    const direction = keyboard[
        event.key.toLowerCase()
    ];

    if (
        !direction ||
        !state ||
        state.isOver ||
        state.puzzleQuestion
    ) {
        return;
    }

    // Prevent arrow keys from scrolling the page.

    event.preventDefault();

    movePlayer(direction);
});

// ON-SCREEN MOVEMENT BUTTONS

for (const button of movementButtons) {

    button.addEventListener("click", () => {

        movePlayer(button.dataset.direction);
    });
}

// PUZZLE SUBMISSION

answerForm.addEventListener("submit", event => {

    event.preventDefault();

    if (
        !state ||
        busy ||
        needsSync ||
        state.isOver ||
        !state.puzzleQuestion ||
        isPuzzleRevealing()
    ) {
        return;
    }

    if (!answerInput.reportValidity())
        return;

    sendAction("answer", {

        nodeId: state.currentNodeId,

        answer: answerInput.value
    });
});

// MANUAL SYNCHRONIZATION

syncButton.addEventListener("click", loadState);

// INITIALIZE GAME

updateControls();

loadState();
