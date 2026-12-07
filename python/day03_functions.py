def get_tasks_by_owner(tasks, owner):
    ...

def get_overdue_tasks(tasks, today="2026-12-07"):   # default argument
    ...

def summarise(owner, count, overdue=0):             # call it with keyword args:
    ...                                             # summarise("Priya", 2, overdue=1)