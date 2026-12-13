
const SVG_NS = "http://www.w3.org/2000/svg";

const COLUMN_SPACING = 70;
const ROW_SPACING = 65;
const VISIBLE_COLUMNS = 9;

function svgElement(tag, attributes = {}) {

    const element = document.createElementNS(
        SVG_NS,
        tag
    );

    for (const [key, value] of Object.entries(attributes)) {

        element.setAttribute(key, value);
    }

    return element;
}

export function renderNetwork(svg, state, onMove) {

    // Remove the previous drawing.
    svg.replaceChildren();

    const nodes = state.nodes;

    const current = nodes.find(
        n => n.id === state.currentNodeId
    );

    if (!current)
        return;

    const nodeLookup = new Map(
        nodes.map(n => [n.id, n])
    );

    const available = new Set(
        state.availableNodeIds
    );

    // CAMERA POSITION

    const maxX = nodes.reduce(
        (maximum, node) => Math.max(maximum, node.x),
        0
    );

    const cameraX = Math.min(

        Math.max(0, current.x - 3),

        Math.max(0, maxX - VISIBLE_COLUMNS + 1)
    );

    const lastVisibleX =
        cameraX + VISIBLE_COLUMNS - 1;

    function screenX(node) {

        return 35 +
            (node.x - cameraX) * COLUMN_SPACING;
    }

    function screenY(node) {

        return 35 + node.y * ROW_SPACING;
    }

    function isVisible(node) {

        return node.x >= cameraX &&
            node.x <= lastVisibleX;
    }

    // DRAW COLUMN LABELS

    for (let i = 0; i < VISIBLE_COLUMNS; i++) {

        const label = svgElement("text", {

            x: 35 + i * COLUMN_SPACING,

            y: 320,

            class: "column-label",

            "text-anchor": "middle"
        });

        label.textContent = cameraX + i;

        svg.appendChild(label);
    }

    // DRAW CONNECTIONS FIRST

    for (const node of nodes) {

        for (const targetId of node.connectedNodeIds) {

            const target = nodeLookup.get(targetId);

            if (!target)
                continue;

            // Avoid drawing each bidirectional
            // connection twice.

            if (node.id.localeCompare(targetId) >= 0)
                continue;

            if (!isVisible(node) &&
                !isVisible(target))
                continue;

            const highlighted =

                (node.id === current.id &&
                    available.has(target.id)) ||

                (target.id === current.id &&
                    available.has(node.id));

            const line = svgElement("line", {

                x1: screenX(node),

                y1: screenY(node),

                x2: screenX(target),

                y2: screenY(target),

                class: highlighted
                    ? "network-edge available-edge"
                    : "network-edge"
            });

            svg.appendChild(line);
        }
    }

    // DRAW VISIBLE NODES

    for (const node of nodes.filter(isVisible)) {

        const isCurrent =
            node.id === current.id;

        const canMove =
            available.has(node.id) &&
            !state.isOver &&
            !state.puzzleQuestion;

        const classes = [
            "network-node",
            "node-" + node.type.toLowerCase()
        ];

        if (node.isVisited)
            classes.push("node-visited");

        if (isCurrent)
            classes.push("node-current");

        if (canMove)
            classes.push("node-available");

        const group = svgElement("g", {

            transform:
                `translate(${screenX(node)}, ${screenY(node)})`,

            class: classes.join(" ")
        });

        // Tooltip

        const title = svgElement("title");

        title.textContent =
            `${node.type} (${node.x}, ${node.y})` +
            (node.isVisited ? " - Visited" : "");

        group.appendChild(title);

        // Player outline

        if (isCurrent) {

            const ring = svgElement("circle", {

                r: 25,

                class: "player-ring"
            });

            group.appendChild(ring);
        }

        // Actual node circle

        const circle = svgElement("circle", {

            r: 16,

            class: "node-circle"
        });

        group.appendChild(circle);

        // Node symbol

        const text = svgElement("text", {

            x: 0,

            y: 4,

            "text-anchor": "middle",

            class: "node-label"
        });

        if (isCurrent) {

            text.textContent = "●";

        } else if (node.isVisited) {

            text.textContent = "✓";

        } else {

            switch (node.type) {

                case "Source":
                    text.textContent = "S";
                    break;

                case "Bonus":
                    text.textContent = "+";
                    break;

                case "Penalty":
                    text.textContent = "−";
                    break;

                default:
                    text.textContent = "·";
                    break;
            }
        }

        group.appendChild(text);

        // Allow mouse movement as well as keyboard.

        if (canMove) {

            group.addEventListener("click", () => {

                onMove(node.id);
            });
        }

        svg.appendChild(group);
    }
}
