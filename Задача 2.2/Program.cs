
double a;
Console.Write("Введите значение a: ");
double e = Convert.ToDouble(Console.ReadLine());
a = (Math.Pow(e, 2) + 10) / Math.Sqrt(Math.Pow(e, 2) + 1);
Console.WriteLine($"Значение функции при a = {e} равно: {a}");