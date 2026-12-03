# 1. Strings
# C#:  string name = "Ajit";
#      Console.WriteLine(name.ToUpper());
name = "Ajit"                      # no type, no semicolon
print(name.upper())                # methods are lowercase

# 2. Numbers
# C#:  int tasks = 10; double done = 7;
#      Console.WriteLine(done / tasks * 100);
tasks = 10
done = 7
print(done / tasks * 100)          # 70.0  (/ always gives a decimal)
print(done // tasks)               # 0     (// is integer division, like int/int in C#)

# 3. Lists
# C#:  var owners = new List<string> { "Priya", "Rahul" };
#      owners.Add("Sana");
#      Console.WriteLine(owners.Count);
owners = ["Priya", "Rahul"]
owners.append("Sana")              # Add → append
print(len(owners))                 # .Count → len()
print(owners[0], owners[-1])       # -1 = last item (no C# equivalent before ^1)

# 4. If statements
# C#:  string status = "Delayed";
#      if (status == "Delayed") { Console.WriteLine("Chase owner"); }
#      else if (status == "AtRisk") { Console.WriteLine("Watch"); }
#      else { Console.WriteLine("OK"); }
status = "Delayed"
if status == "Delayed":            # colon, no brackets
    print("Chase owner")           # indentation replaces { }
elif status == "AtRisk":           # else if → elif
    print("Watch")
else:
    print("OK")

# 5. f-strings (string interpolation)
# C#:  Console.WriteLine($"{name} has {tasks - done} tasks left ({done / tasks:P0} done)");
print(f"{name} has {tasks - done} tasks left ({done / tasks:.0%} done)")   # $"..." → f"..."