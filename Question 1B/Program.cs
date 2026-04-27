using EmfuleniMunicipality;



static void PrintBanner()
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("       EMFULENI MUNICIPALITY SERVICE MANAGEMENT          ");
    Console.ResetColor();
    Console.WriteLine();
}

static void PrintHeader(string title)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"\n{'─',1}{'─',1} {title} {'─',1}{'─',1}");
    Console.ResetColor();
}

static int ReadInt(string prompt, int min, int max)
{
    int result;
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out result) && result >= min && result <= max)
            return result;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  ✗  Please enter a whole number between {min} and {max}.");
        Console.ResetColor();
    }
}

static double ReadDouble(string prompt, double min = 0)
{
    double result;
    while (true)
    {
        Console.Write(prompt);
        if (double.TryParse(Console.ReadLine(), out result) && result >= min)
            return result;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"  x Please enter a valid number (minimum {min}).");
        Console.ResetColor();
    }
}

static string ReadString(string prompt)
{
    string? value;
    do
    {
        Console.Write(prompt);
        value = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(value))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  x This field cannot be empty.");
            Console.ResetColor();
        }
    } while (string.IsNullOrEmpty(value));
    return value;
}


PrintBanner();

var manager = new UtilitiesManager();
var residents = new List<Resident>();
var requestQueue = new Queue<ServiceRequest>();
var processedList = new List<ServiceRequest>();


//  STEP 1 — Capture Residents

PrintHeader("STEP 1: RESIDENT REGISTRATION");

int residentCount = ReadInt("Enter the number of residents: ", 1, 100);

for (int i = 0; i < residentCount; i++)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\n  Resident {i + 1} of {residentCount}");
    Console.ResetColor();

    string name = ReadString("    Full Name       : ");
    string address = ReadString("    Address         : ");
    string accNum = ReadString("    Account Number  : ");
    double usage = ReadDouble("    Monthly Usage   : ", 0);

    residents.Add(new Resident(name, address, accNum, usage));
    Console.WriteLine("  ✓  Resident added successfully.");
}


//  STEP 2 — Capture Service Requests

PrintHeader("STEP 2: SERVICE REQUEST CAPTURE");

int requestCount = ReadInt("\nEnter the number of service requests: ", 1, 200);

for (int i = 0; i < requestCount; i++)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"\n  Service Request {i + 1} of {requestCount}");
    Console.ResetColor();

    // Show resident list for selection
    Console.WriteLine("  Available Residents:");
    for (int r = 0; r < residents.Count; r++)
        Console.WriteLine($"    [{r + 1}] {residents[r].Name}  (Acc: {residents[r].AccountNumber})");

    int residentIndex = ReadInt("    Select Resident [#] : ", 1, residents.Count) - 1;
    string requestType = ReadString("    Request Type        : ");
    int priority = ReadInt("    Priority Level (1-5): ", 1, 5);
    int severity = ReadInt("    Severity Level (1-10): ", 1, 10);
    double hours = ReadDouble("    Estimated Hours     : ", 0.5);

    var req = new ServiceRequest(requestType, priority, severity, hours, residents[residentIndex]);
    requestQueue.Enqueue(req);

    Console.WriteLine($"  ✓  Request REQ-{req.RequestId:D3} added to the queue.");
}


//  STEP 3 — Display Pending Requests

PrintHeader("STEP 3: PENDING SERVICE REQUEST QUEUE");

if (requestQueue.Count == 0)
{
    Console.WriteLine("  No pending requests.");
}
else
{
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine($"  {"#",-4} {"REQ-ID",-8} {"Type",-25} {"Priority",-10} {"Severity",-10} {"Urgency",8}");
    Console.WriteLine(new string('─', 70));
    Console.ResetColor();

    int pos = 1;
    foreach (var req in requestQueue)
    {
        double score = manager.CalculateUrgencyScore(req);
        Console.WriteLine($"  {pos,-4} REQ-{req.RequestId:D3}  {req.RequestType,-25} {req.PriorityLevel,4}/5     " +
                          $"{req.SeverityLevel,4}/10   {score,8:F2}");
        pos++;
    }
    Console.WriteLine(new string('─', 70));
}


//  STEP 4 — Interactive Processing

PrintHeader("STEP 4: INTERACTIVE REQUEST PROCESSING");

while (requestQueue.Count > 0)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"\n  {requestQueue.Count} request(s) remaining in queue.");
    Console.ResetColor();

    // Rebuild numbered list from current queue snapshot
    var snapshot = requestQueue.ToList();
    Console.WriteLine("\n  Pending requests:");
    for (int i = 0; i < snapshot.Count; i++)
    {
        double s = manager.CalculateUrgencyScore(snapshot[i]);
        Console.WriteLine($"    [{i + 1}] REQ-{snapshot[i].RequestId:D3}  " +
                          $"{snapshot[i].RequestType,-25}  Urgency: {s:F2}");
    }

    Console.WriteLine("\n  [0] Stop processing (exit early)");
    int choice = ReadInt("\n  Select a request to process: ", 0, snapshot.Count);

    if (choice == 0)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("  Processing stopped by user.");
        Console.ResetColor();
        break;
    }

    // Rebuild queue without the chosen item
    var chosen = snapshot[choice - 1];
    snapshot.RemoveAt(choice - 1);

    requestQueue.Clear();
    foreach (var r in snapshot)
        requestQueue.Enqueue(r);

    chosen.IsProcessed = true;
    processedList.Add(chosen);

    
    //  STEP 5 — Generate Report
  
    Console.WriteLine();
    manager.GenerateReport(chosen);

    if (requestQueue.Count > 0)
    {
        Console.Write("  Press ENTER to continue...");
        Console.ReadLine();
    }
}


//  STEP 6 — Summary

PrintHeader("STEP 6: PROCESSING SUMMARY");

manager.GenerateSummary(processedList);

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine("  Thank you for using the Emfuleni Municipality Service System.");
Console.ResetColor();
Console.WriteLine();