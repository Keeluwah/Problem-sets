string choice;
double radius, result, pi=3.1416;
Console.WriteLine("Choose an option:");
Console.WriteLine("[A] Compute Area");
Console.WriteLine("[P] Compute Perimeter");
Console.WriteLine("[X] Exit");
Console.WriteLine("Enter your choice (A/P/X): ");
choice = Console.ReadLine(); 

switch (choice)
{
    case "A":
    case "a":
        Console.WriteLine("Enter radius of the circle: ");
        radius = Convert.ToDouble(Console.ReadLine());
        result = pi * radius * radius;
        Console.WriteLine("The area of the circle is " + result);
        break;
    case "P":
    case "p":
        Console.WriteLine("Enter radius of the circle: ");
        radius = Convert.ToDouble(Console.ReadLine());
        result = 2 * pi * radius;
        Console.WriteLine("The perimeter of the circle is " + result);
        break;
    case "X":
    case "x":
        Console.WriteLine("Exiting program.");
        break;
    default:
        Console.WriteLine("Invalid!");
        break;
}