"""Renders progress.txt into progress.svg, the star card shown in the README.

Usage, from anywhere:  python progress/render.py
"""

from pathlib import Path

HERE = Path(__file__).parent
DATA = HERE / "progress.txt"
OUTPUT = HERE / "progress.svg"

MAX_DAYS = 25

# Colours follow the Advent of Code site: gold for both stars, silver for one.
BACKGROUND = "#0f0f23"
TEXT = "#cccccc"
DIM = "#7a7a99"
STAR_COLOURS = {"2": "#ffff66", "1": "#9999cc", "0": "#3a3a55"}

FONT = "ui-monospace, SFMono-Regular, 'SF Mono', Menlo, Consolas, 'Liberation Mono', monospace"

WIDTH = 760
FIRST_STAR_X = 92
STAR_PITCH = 22
STAR_RADIUS = 4.2
HEADER_Y = 32
FIRST_ROW_Y = 60
ROW_HEIGHT = 26
COUNT_X = WIDTH - 24


def read_years():
    years = []
    for number, line in enumerate(DATA.read_text(encoding="utf-8").splitlines(), start=1):
        line = line.strip()
        if not line or line.startswith("#"):
            continue
        parts = line.split()
        if len(parts) != 2:
            raise SystemExit(f"{DATA.name} line {number}: expected '<year> <digits>', got '{line}'")
        year, days = parts
        if not year.isdigit() or set(days) - set("012") or not 1 <= len(days) <= MAX_DAYS:
            raise SystemExit(f"{DATA.name} line {number}: use 1 to {MAX_DAYS} digits of 0, 1 or 2 per year")
        years.append((year, days))
    if not years:
        raise SystemExit(f"{DATA.name} has no years")
    return years


def star(cx, cy):
    r = STAR_RADIUS
    dx, dy = r * 0.866, r * 0.5
    return (
        f"M{cx:g} {cy - r:g}v{2 * r:g}"
        f"M{cx - dx:.2f} {cy - dy:.2f}l{2 * dx:.2f} {2 * dy:.2f}"
        f"M{cx - dx:.2f} {cy + dy:.2f}l{2 * dx:.2f} {-2 * dy:.2f}"
    )


def render(years):
    legend_y = FIRST_ROW_Y + len(years) * ROW_HEIGHT + 8
    height = legend_y + 20
    summary = ", ".join(f"{year}: {sum(map(int, days))} of {2 * len(days)} stars" for year, days in years)

    stars = {"2": [], "1": [], "0": []}
    text = []

    for day in range(1, MAX_DAYS + 1):
        x = FIRST_STAR_X + (day - 1) * STAR_PITCH
        text.append(f'<text x="{x}" y="{HEADER_Y}" font-size="10" fill="{DIM}" text-anchor="middle">{day}</text>')

    for row, (year, days) in enumerate(years):
        cy = FIRST_ROW_Y + row * ROW_HEIGHT
        text.append(f'<text x="24" y="{cy + 5}" font-size="14" fill="{TEXT}">{year}</text>')
        for index, state in enumerate(days):
            stars[state].append(star(FIRST_STAR_X + index * STAR_PITCH, cy))
        earned, total = sum(map(int, days)), 2 * len(days)
        text.append(
            f'<text x="{COUNT_X}" y="{cy + 5}" font-size="13" text-anchor="end">'
            f'<tspan fill="{STAR_COLOURS["2"]}">{earned}</tspan><tspan fill="{DIM}">/{total}</tspan></text>'
        )

    legend = [("2", "both parts", 28), ("1", "part 1 only", 130), ("0", "not solved yet", 240)]
    for state, label, x in legend:
        stars[state].append(star(x, legend_y - 4))
        text.append(f'<text x="{x + 12}" y="{legend_y}" font-size="11" fill="{DIM}">{label}</text>')

    groups = []
    for state in ("0", "1", "2"):
        glow = ' filter="url(#glow)"' if state == "2" else ""
        groups.append(
            f'<path d="{"".join(stars[state])}" stroke="{STAR_COLOURS[state]}" '
            f'stroke-width="1.7" stroke-linecap="round" fill="none"{glow}/>'
        )

    return "\n".join(
        [
            f'<svg xmlns="http://www.w3.org/2000/svg" width="{WIDTH}" height="{height}" '
            f'viewBox="0 0 {WIDTH} {height}" role="img" aria-labelledby="title desc">',
            '<title id="title">Advent of Code progress</title>',
            f'<desc id="desc">{summary}</desc>',
            '<defs><filter id="glow" x="-5%" y="-20%" width="110%" height="140%">'
            '<feGaussianBlur stdDeviation="1.6" result="blur"/>'
            '<feMerge><feMergeNode in="blur"/><feMergeNode in="SourceGraphic"/></feMerge></filter></defs>',
            f'<rect width="{WIDTH}" height="{height}" rx="8" fill="{BACKGROUND}"/>',
            f'<g font-family="{FONT}">',
            *text,
            "</g>",
            *groups,
            "</svg>",
            "",
        ]
    )


def main():
    years = read_years()
    OUTPUT.write_text(render(years), encoding="utf-8", newline="\n")
    for year, days in years:
        print(f"{year}: {sum(map(int, days))}/{2 * len(days)}")
    print(f"Wrote {OUTPUT}")


if __name__ == "__main__":
    main()
