Console.WriteLine("Please enter student name: ");
String name = Console.ReadLine();
// Validate name
if (name == null)
{
    Console.WriteLine("Name cannot be empty. Please restart the program and enter a valid name.");
    return;
}
Console.WriteLine("Enter mark for suject 1: ");
int mark1 = Int32.Parse(Console.ReadLine());
Console.WriteLine("Enter mark for suject 2: ");
int mark2 = Int32.Parse(Console.ReadLine());
Console.WriteLine("Enter mark for suject 3: ");
int mark3 = Int32.Parse(Console.ReadLine());

// Validate marks
if (mark1 > 100 || mark2 > 100 || mark3 > 100){
    Console.WriteLine("Marks cannot be greater than 100. Please restart the program and enter valid marks.");
return;
}


double average = (mark1 + mark2 + mark3) / 3;
int sum = mark1 + mark2 + mark3;
string result;
bool passed = false;

// Determine if the student passed or failed based on the average mark
if (average >= 50.00)
{
    passed = true;
    result = "Passed";

} else
{
    result = "Failed";
}

// Display the results
Console.WriteLine("\n\n---STUDENT RESULTS---");
Console.WriteLine($"Student name: {name}");
Console.WriteLine($"Total Marks: {sum}");
Console.WriteLine($"Student Average: {average}");
Console.WriteLine($"Student Result: {result}");
// Display the date and time when the results were issued
DateTime now = DateTime.Now;
var time = now.ToString("hh:mm:ss tt"); 
var date = now.ToString("D");
Console.WriteLine($"Results issued at: {date} {time}");




