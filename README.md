Patient Registration Console App (C#)

A lightweight C# console application demonstrating full CRUD (Create, Read, Update, Delete) operations for managing patient records in memory.

Features
Register a patient with an auto-incremented unique ID, name, age, and gender.
View all patients in a clean, formatted summary list (with empty-state handling).
Edit patient details by ID—press Enter on any field to keep its current value.
Delete a patient by ID with explicit y/n confirmation before removing the record.
Defensive input validation using int.TryParse, age range checks (0–130), null-safety operators (?., ??, is null), and guard clauses to prevent crashes from invalid input.
Tech Stack
Language: C#
Runtime / SDK: .NET 10 SDK (console application)
How to Run
Make sure you have the .NET 10 SDK installed.
Clone this repository and open the folder:
bash
git clone <your-repo-url>
cd <your-repo-name>
Run the app:
bash
dotnet run
Menu Preview
text
=== Patient Registration ===
1. Register patient
2. View patients
3. Edit patient
4. Delete patient
5. Exit
Enter your choice (1-5):
Notes & Future Improvements
Records are currently stored in an in-memory List<Patient> and reset when the application closes.
Planned enhancements:
Persist data to a JSON file using System.Text.Json.
Add search/filtering by patient name.
Separate business logic from console I/O for unit testing.
Replace List<Patient> lookup with a Dictionary<int, Patient> for O(1) ID lookups at scale.
