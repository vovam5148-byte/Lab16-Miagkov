Console.Write("Введите фамилию и имя: ");
string fullName = (Console.ReadLine() ?? "").Trim();

if (string.IsNullOrWhiteSpace(fullName)) {
    Console.WriteLine("ФИО не введено.");
    return;
}

int total = 0;

foreach (char symbol in fullName) {
    total += symbol;
}

int variant = total % 8 + 1;

Console.WriteLine($"Ваш вариант: №{variant}");

//#1 Вариант.

int[] temperatures = { 18, 7, 23, 4, 15, 9 };

Console.WriteLine("До сортировки:");
Console.WriteLine(string.Join(", ", temperatures));

Array.Sort(temperatures);

Console.WriteLine("После сортировки (по возрастанию):");
Console.WriteLine(string.Join(", ", temperatures));
Console.WriteLine($"Самая низкая температура: {temperatures[0]}");
Console.WriteLine($"Самая высокая температура: {temperatures[temperatures.Length - 1]}");