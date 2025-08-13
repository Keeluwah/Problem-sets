int score;
string result;

Console.WriteLine("Enter Score: ");
score = Convert.ToInt32(Console.ReadLine());

result = (score >= 55) ? "Passed" : "Failed";
Console.WriteLine(result);