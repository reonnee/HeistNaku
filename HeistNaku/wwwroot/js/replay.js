
(() => {

    const svg = document.getElementById("replayNetwork");

    if (!svg)
        return;

    const steps = [

        ...document.querySelectorAll("#replaySteps span")

    ].map(element => ({

        x: Number(element.dataset.x),

        y: Number(element.dataset.y),

        type: element.dataset.type

    }));

    if (steps.length === 0)
        return;

    const slider =
        document.getElementById("replaySlider");

    const progress =
        document.getElementById("replayProgress");

    const SVG_NS = "http://www.w3.org/2000/svg";

    const colors = {

        Source: "#4dffa6",

        Normal: "#849aa8",

        Bonus: "#efbd45",

        Penalty: "#ff5367"
    };

    let index = 0;

    let playback = null;

    function createElement(tag, attributes) {

        const element = document.createElementNS(
            SVG_NS, tag
        );

        for (const [key, value] of
            Object.entries(attributes)) {

            element.setAttribute(key, value);
        }

        return element;
    }

    function draw() {

        svg.replaceChildren();

        const current = steps[index];

        const cameraX = Math.max(
            0, current.x - 3
        );

        const screenX = node =>
            35 + (node.x - cameraX) * 70;

        const screenY = node =>
            35 + node.y * 65;

        const visible = node =>
            node.x >= cameraX &&
            node.x < cameraX + 9;

        // DRAW THE RECORDED MOVEMENT PATH

        for (let i = 1; i <= index; i++) {

            const previous = steps[i - 1];

            const next = steps[i];

            if (!visible(previous) &&
                !visible(next))
                continue;

            const line = createElement("line", {

                x1: screenX(previous),

                y1: screenY(previous),

                x2: screenX(next),

                y2: screenY(next),

                stroke: "#399b76",

                "stroke-width": 3
            });

            svg.appendChild(line);
        }

        // DRAW UNIQUE VISITED NODES

        const visitedNodes = new Map();

        for (let i = 0; i <= index; i++) {

            const node = steps[i];

            visitedNodes.set(
                `${node.x},${node.y}`,
                node
            );
        }

        for (const node of visitedNodes.values()) {

            if (!visible(node))
                continue;

            const color =
                colors[node.type] || colors.Normal;

            const circle = createElement("circle", {

                cx: screenX(node),

                cy: screenY(node),

                r: 15,

                fill: "#142730",

                stroke: color,

                "stroke-width": 2
            });

            svg.appendChild(circle);

            const label = createElement("text", {

                x: screenX(node),

                y: screenY(node) + 4,

                fill: color,

                "text-anchor": "middle",

                "font-size": 13
            });

            label.textContent =

                node.type === "Bonus" ? "+" :

                    node.type === "Penalty" ? "−" :

                        node.type === "Source" ? "S" : "·";

            svg.appendChild(label);
        }

        // DRAW CURRENT PLAYER POSITION

        const player = createElement("circle", {

            cx: screenX(current),

            cy: screenY(current),

            r: 21,

            fill: "none",

            stroke: "#4dffa6",

            "stroke-width": 3,

            "stroke-dasharray": "4 4"
        });

        svg.appendChild(player);

        // UPDATE PLAYBACK INFORMATION

        slider.value = index;

        const farthest = steps
            .slice(0, index + 1)
            .reduce(
                (max, node) => Math.max(max, node.x),
                0
            );

        progress.textContent =

            `Movement ${index} / ${steps.length - 1}` +

            ` | Position (${current.x}, ${current.y})` +

            ` | Farthest depth: ${farthest}`;
    }

    function pause() {

        if (playback !== null) {

            clearInterval(playback);

            playback = null;
        }
    }

    function next() {

        if (index >= steps.length - 1) {

            pause();

            return;
        }

        index++;

        draw();

        if (index === steps.length - 1)
            pause();
    }

    function previous() {

        pause();

        index = Math.max(0, index - 1);

        draw();
    }

    function restart() {

        pause();

        index = 0;

        draw();
    }

    function play() {

        pause();

        if (index >= steps.length - 1) {

            index = 0;

            draw();
        }

        playback = setInterval(next, 400);
    }

    document.getElementById("replayPlay")
        .addEventListener("click", play);

    document.getElementById("replayPause")
        .addEventListener("click", pause);

    document.getElementById("replayNext")
        .addEventListener("click", () => {

            pause();

            next();
        });

    document.getElementById("replayPrevious")
        .addEventListener("click", previous);

    document.getElementById("replayRestart")
        .addEventListener("click", restart);

    slider.addEventListener("input", () => {

        pause();

        index = Number(slider.value);

        draw();
    });

    draw();

})();
