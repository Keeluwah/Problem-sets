int number;

Console.WriteLine("Enter a number: ");
number = Convert.ToInt32(Console.ReadLine());

if (number > 0)
{
    Console.WriteLine($"The number {number} is positive.");
}
else
{
    Console.WriteLine($"The number {number} is negative.");
}
