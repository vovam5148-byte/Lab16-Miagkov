int[] numbers = { 8, 3, 6, 1, 5, 9, 2 };

Console.WriteLine("Элементы массива:");
Console.WriteLine(string.Join(", ", numbers));

Console.WriteLine($"Количество элементов: {numbers.Length}");

Console.WriteLine("Перебор массива:");

foreach (int number in numbers) {
    Console.WriteLine(number);
}

int[] numbers = { 20, 20 };

Console.WriteLine("До обмена:");
Console.WriteLine(string.Join(", ", numbers));

int temp = numbers[0];
numbers[0] = numbers[1];
numbers[1] = temp;

Console.WriteLine("После обмена:");
Console.WriteLine(string.Join(", ", numbers));