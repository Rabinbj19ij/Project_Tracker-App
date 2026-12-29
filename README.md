Task & Project Tracker:
This is my C# console app for helping a small team keep track of their work. The idea is simple: add tasks, give them to someone and see what's due.

How to run it:
Open the project in Visual Studio and press F5.

What I've done so far:
I started with the menu as (tasknova) then added the choices for priority and status. After that I created IIdentifiable an interface that says every task must have an ID. Next I made the TaskItem class, which stores task the details like the title, assignee, deadline, priority, and status.
I also added two types of tasks:
- FeatureTask: For adding new features to the software.
- BugTask: For fixing problems in the software.
Both classes inherit from TaskItem so they can reuse the same task details and methods.


What's next
I still need to add JSON saving, TXT logging, searching, sorting, task management, and unit tests.
The menu options don't perform their actual functions yet. They only display their names

