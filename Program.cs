var patients = new List<Patient>();
int nextId = 1;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Patient Registration ===");
    Console.WriteLine("1. Register patient");
    Console.WriteLine("2. View patients");
    Console.WriteLine("3. Edit patient");
    Console.WriteLine("4. Delete patient");
    Console.WriteLine("5. Exit");
    Console.Write("Enter your choice (1-5): ");

    string choice = Console.ReadLine()?.Trim() ?? "";
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            RegisterPatient(patients, ref nextId);
            break;
        case "2":
            ViewPatients(patients);
            break;
        case "3":
            EditPatient(patients);
            break;
        case "4":
            DeletePatient(patients);
            break;
        case "5":
            Console.WriteLine("Exiting the program.");
            return;
        default:
            Console.WriteLine("Invalid choice. Please enter a number between 1 and 5.");
            break;
    }
}

void RegisterPatient(List<Patient> patients, ref int nextId)
{
    Console.WriteLine("=== Register Patient ===");
    Console.Write("Enter patient name: ");
    string name = Console.ReadLine()?.Trim() ?? "";

    int age = ReadAge("Enter patient age: ");

    Console.Write("Enter patient gender: ");
    string gender = Console.ReadLine()?.Trim() ?? "";

    var newPatient = new Patient
    {
        Id = nextId++,
        Name = name,
        Age = age,
        Gender = gender
    };

    patients.Add(newPatient);
    Console.WriteLine($"Patient {name} registered successfully with ID {newPatient.Id}.");
}

void ViewPatients(List<Patient> patients)
{
    Console.WriteLine("=== Patients List ===");
    if (patients.Count == 0)
    {
        Console.WriteLine("No patients registered yet.");
        return;
    }

    foreach (var p in patients)
    {
        Console.WriteLine($"ID: {p.Id} | Name: {p.Name} | Age: {p.Age} | Gender: {p.Gender}");
    }
}

void EditPatient(List<Patient> patients)
{
    var patient = FindPatientById(patients, "edit");
    if (patient is null) return;

    Console.WriteLine("Press Enter to keep the current value.");

    Console.Write($"Name ({patient.Name}): ");
    string newName = Console.ReadLine()?.Trim() ?? "";
    if (!string.IsNullOrEmpty(newName))
        patient.Name = newName;

    Console.Write($"Age ({patient.Age}): ");
    string newAgeText = Console.ReadLine()?.Trim() ?? "";
    if (!string.IsNullOrEmpty(newAgeText))
    {
        if (int.TryParse(newAgeText, out int newAge) && newAge >= 0 && newAge <= 130)
            patient.Age = newAge;
        else
            Console.WriteLine("Invalid age. Keeping the previous age.");
    }

    Console.Write($"Gender ({patient.Gender}): ");
    string newGender = Console.ReadLine()?.Trim() ?? "";
    if (!string.IsNullOrEmpty(newGender))
        patient.Gender = newGender;

    Console.WriteLine($"Patient ID {patient.Id} updated successfully.");
}

void DeletePatient(List<Patient> patients)
{
    var patient = FindPatientById(patients, "delete");
    if (patient is null) return;

    Console.Write($"Are you sure you want to delete {patient.Name} (ID {patient.Id})? (y/n): ");
    string confirm = Console.ReadLine()?.Trim() ?? "";

    if (confirm.Equals("y", StringComparison.OrdinalIgnoreCase))
    {
        patients.Remove(patient);
        Console.WriteLine($"Patient ID {patient.Id} deleted.");
    }
    else
    {
        Console.WriteLine("Delete cancelled.");
    }
}

Patient? FindPatientById(List<Patient> patients, string action)
{
    if (patients.Count == 0)
    {
        Console.WriteLine("No patients registered yet.");
        return null;
    }

    ViewPatients(patients);
    Console.Write($"Enter the patient ID to {action}: ");
    string input = Console.ReadLine()?.Trim() ?? "";

    if (!int.TryParse(input, out int id))
    {
        Console.WriteLine("Invalid ID. Please enter a number.");
        return null;
    }

    var patient = patients.Find(p => p.Id == id);
    if (patient is null)
    {
        Console.WriteLine($"No patient found with ID {id}.");
    }

    return patient;
}

int ReadAge(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine()?.Trim() ?? "";
        if (int.TryParse(input, out int age) && age >= 0 && age <= 130)
            return age;

        Console.WriteLine("Please enter a valid age between 0 and 130.");
    }
}

class Patient
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public string Gender { get; set; } = "";
}
