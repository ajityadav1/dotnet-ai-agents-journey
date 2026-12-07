tasks = [
    {"id": 1, "title": "Vendor API integration", "owner": "Priya", "status": "InProgress", "due": "2026-11-28"},
    {"id": 3, "title": "Data migration script", "owner": "Rahul", "status": "Done", "due": "2026-11-30"},
    {"id": 7, "title": "Licence renewal", "owner": "Kiran", "status": "NotStarted", "due": "2026-11-25"},
]

# C#: tasks.Where(t => t.Owner == "Priya").ToList()
priya = [t for t in tasks if t["owner"] == "Priya"]

# C#: tasks.Where(t => t.Status != "Done").Select(t => t.Title).ToList()
open_titles = [t["title"] for t in tasks if t["status"] != "Done"]

print(priya)
print(open_titles)