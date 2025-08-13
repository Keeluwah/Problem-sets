int age;
double income;
Console.WriteLine("Enter age: ");
age = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter monthly income: ");
income = Convert.ToDouble(Console.ReadLine());

if (age >= 25 && age <= 35 && income > 50000)
 {
   Console.WriteLine("Young Professional");
} else if (age >= 36 && age <= 55 && income > 70000)
{
    Console.WriteLine("Middle-Aged Professional");
} else if (age >= 56 && income < 30000)
{
     Console.WriteLine("Senior Citizen");
} else
{
     Console.WriteLine("Other");
}