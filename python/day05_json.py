import json
from pathlib import Path

path = Path(__file__).parent.parent / "day03-tools" / "tasks.json"

with open(path, encoding="utf-8") as f:      # "with" closes the file, like C#'s "using"
    tasks = json.load(f)                     # → a list of dicts

overdue = [t for t in tasks if t["status"] != "Done" and t["dueDate"] < "2026-12-07"]
for t in overdue:
    print(f"{t['owner']}: {t['title']} (due {t['dueDate']})")

with open(Path(__file__).parent / "overdue.json", "w", encoding="utf-8") as f:
    json.dump(overdue, f, indent=2)          # write JSON back out