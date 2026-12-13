export function formatTime(milliseconds) {

    const seconds = Math.ceil(
        Math.max(0, milliseconds) / 1000
    );

    const minutes = Math.floor(seconds / 60);
    const remainingSeconds = seconds % 60;

    return (
        String(minutes).padStart(2, "0") +
        ":" +
        String(remainingSeconds).padStart(2, "0")
    );
}

export function createCountdown(onTick) {

    let deadline = 0;
    let active = false;

    function tick() {

        if (!active)
            return;

        const remaining = Math.max(
            0,
            deadline - performance.now()
        );

        onTick(remaining);
    }

    setInterval(tick, 100);

    return {

        sync(milliseconds, running) {

            deadline =
                performance.now() +
                Math.max(0, milliseconds);

            active = running;

            if (active) {
                tick();
            } else {
                onTick(0);
            }
        },

        stop() {
            active = false;
        }
    };
}