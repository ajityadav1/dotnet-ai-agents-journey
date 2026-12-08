import csv, json
from pathlib import Path
from collections import Counter

tasks = json.loads(Path("../day03-tools/tasks.json").read_text(encoding="utf-8"))

# count open tasks per owner (C#: GroupBy + Count)
open_by_owner = Counter(t["Owner"] for t in tasks if t["Status"] != "Done")

with open("open_tasks.csv", "w", newline="", encoding="utf-8") as f:
    writer = csv.writer(f)
    writer.writerow(["Owner", "OpenTasks"])
    for owner, count in open_by_owner.most_common():
        writer.writerow([owner, count])

print(open_by_owner)