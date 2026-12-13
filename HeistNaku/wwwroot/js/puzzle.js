
const question =
    document.getElementById("puzzleQuestion");

const instruction =
    document.getElementById("puzzleInstruction");

const typeLabel =
    document.getElementById("puzzleTypeLabel");

const tiles =
    document.getElementById("puzzleTiles");

const answerInput =
    document.getElementById("puzzleAnswer");

let revealing = false;

let revealDeadline = 0;


// CHECK WHETHER MEMORY CODE IS BEING REVEALED

export function isPuzzleRevealing() {

    return revealing;
}


// UPDATE MEMORY REVEAL

export function tickPuzzle() {

    if (!revealing)
        return false;

    if (performance.now() < revealDeadline)
        return false;

    revealing = false;

    question.textContent = "• • • •";

    instruction.textContent =
        "Enter the security code from memory.";

    return true;
}


// RENDER THE CURRENT PUZZLE

export function renderPuzzle(state) {

    // Reset previous puzzle display.

    tiles.replaceChildren();

    tiles.hidden = true;

    revealing = false;

    revealDeadline = 0;

    question.textContent = "";

    if (state.isOver || !state.puzzleQuestion)
        return;

    switch (state.puzzleType) {

        // MATH CHALLENGE

        case "Math":

            typeLabel.textContent =
                "GOLD NODE // MATH CHALLENGE";

            instruction.textContent =
                "Calculate the correct answer.";

            question.textContent =
                state.puzzleQuestion;

            break;


        // NUMBER SEQUENCE

        case "Sequence":

            typeLabel.textContent =
                "GOLD NODE // SEQUENCE CHALLENGE";

            instruction.textContent =
                "Identify the next number.";

            question.textContent =
                state.puzzleQuestion;

            break;


        // MEMORY CHALLENGE

        case "Memory":

            typeLabel.textContent =
                "GOLD NODE // MEMORY CHALLENGE";

            if (
                state.memoryRevealRemainingMilliseconds > 0
            ) {

                revealing = true;

                revealDeadline =

                    performance.now() +

                    state.memoryRevealRemainingMilliseconds;

                question.textContent =

                    (state.memoryCode || "••••")
                        .split("")
                        .join(" ");

                instruction.textContent =
                    "Memorize the security code.";

            } else {

                question.textContent = "• • • •";

                instruction.textContent =
                    "Enter the security code from memory.";
            }

            break;


        // ODD SYMBOL CHALLENGE

        case "OddSymbol":

            typeLabel.textContent =
                "GOLD NODE // VISUAL CHALLENGE";

            instruction.textContent =
                "Select the different symbol, then submit.";

            question.textContent =
                "FIND THE ODD SYMBOL";

            renderSymbolTiles(
                state.puzzleQuestion.split(" ")
            );

            break;


        // FALLBACK FOR OLDER GAME RECORDS

        default:

            typeLabel.textContent =
                "GOLD NODE // SECURITY CHALLENGE";

            instruction.textContent =
                "Enter the correct answer.";

            question.textContent =
                state.puzzleQuestion;

            break;
    }
}


// CREATE THE 3 × 3 SYMBOL GRID

function renderSymbolTiles(symbols) {

    tiles.hidden = false;

    symbols.forEach((symbol, index) => {

        const button =
            document.createElement("button");

        button.type = "button";

        button.className = "puzzle-tile";

        button.setAttribute(
            "aria-label",
            `Symbol ${index + 1}: ${symbol}`
        );

        const icon =
            document.createElement("strong");

        icon.textContent = symbol;

        const number =
            document.createElement("small");

        number.textContent = index + 1;

        button.append(icon, number);

        button.addEventListener("click", () => {

            if (answerInput.disabled)
                return;

            answerInput.value = index + 1;

            for (const tile of tiles.children) {

                tile.classList.remove("selected");
            }

            button.classList.add("selected");
        });

        tiles.appendChild(button);
    });
}
