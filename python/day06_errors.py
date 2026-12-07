import json
from pathlib import Path

def load_tasks(path):
    try:
        with open(path, encoding="utf-8") as f:
            return json.load(f)
    except FileNotFoundError:            # C#: catch (FileNotFoundException)
        print(f"File not found: {path}")
        return []
    except json.JSONDecodeError as e:    # C#: catch (JsonException e)
        print(f"Bad JSON: {e}")
        return []

print(len(load_tasks(Path("missing.json"))))
print(len(load_tasks(Path(__file__).parent.parent / "day03-tools" / "tasks.json")))