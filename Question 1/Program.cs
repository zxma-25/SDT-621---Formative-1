Console.WriteLine("Please enter student name: ");
String name = Console.ReadLine();
Console.WriteLine("Enter mark for suject 1: ");
int mark1 = Int32.Parse(Console.ReadLine());
Console.WriteLine("Enter mark for suject 2: ");
int mark2 = Int32.Parse(Console.ReadLine());
Console.WriteLine("Enter mark for suject 3: ");
int mark3 = Int32.Parse(Console.ReadLine());


double average = (mark1 + mark2 + mark3) / 3;
int sum = mark1 + mark2 + mark3;
string result;
bool passed = false;

if (average >= 50.00)
{
    passed = true;
    result = "Passed";

} else
{
    result = "Failed";
}


Console.WriteLine("\n\n---STUDENT RESULTS---");
Console.WriteLine($"Student name: {name}");
Console.WriteLine($"Total Marks: {sum}");
Console.WriteLine($"Student Average: {average}");
Console.WriteLine($"Student Result: {result}");
Console.WriteLine($"Result issued on: ");
DateTime now = DateTime.Now;


var time = now.ToString("hh:mm:ss tt"); 
var date = now.ToString("D");
Console.WriteLine($"Results issued at: {date} {time}");




