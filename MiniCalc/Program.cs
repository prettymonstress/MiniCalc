var calc = new MiniCalc();

Console.WriteLine("Enter numbers (e.g. 1,2,3):");

string input = Console.ReadLine();

float result = calc.Add(input);

Console.WriteLine($"Result: {result}");

Console.ReadKey();