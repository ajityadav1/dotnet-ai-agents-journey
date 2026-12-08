import json
from pathlib import Path          # C#: Path / File
from datetime import date

path = Path("../day03-tools/tasks.json")
tasks = json.loads(path.read_text(encoding="utf-8"))

today = date(2026, 12, 7)
overdue = [t for t in tasks
           if t["Status"] != "Done" and date.fromisoformat(t["DueDate"]) < today]

for t in overdue:
    print(f"{t['Owner']}: {t['Title']} (due {t['DueDate']})")
print(f"{len(overdue)} overdue")