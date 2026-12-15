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

int[] numbers = { 7, 3, 9, 2 };

for (int j = 0; j < numbers.Length - 1; j++) {
    if (numbers[j] > numbers[j + 1]) {
        int temp = numbers[j];
        numbers[j] = numbers[j + 1];
        numbers[j + 1] = temp;
    }
}

Console.WriteLine(string.Join(", ", numbers));

int[] numbers = { 15, 3, 21, 8, 1, 12 };

for (int i = 0; i < numbers.Length - 1; i++) {
    for (int j = 0; j < numbers.Length - 1; j++) {
        if (numbers[j] > numbers[j + 1]) {
            int temp = numbers[j];
            numbers[j] = numbers[j + 1];
            numbers[j + 1] = temp;
        }
    }
}

Console.WriteLine("Отсортированный массив:");
Console.WriteLine(string.Join(", ", numbers));

int[] numbers = { 42, 15, 7, 33, 21, 4, 18, 15 };

Console.WriteLine("До сортировки:");
Console.WriteLine(string.Join(", ", numbers));

Array.Sort(numbers);

Console.WriteLine("После сортировки:");
Console.WriteLine(string.Join(", ", numbers));

int[] scores = { 74, 91, 58, 83, 67, 100, 42 };

Array.Sort(scores);
Array.Reverse(scores);

Console.WriteLine(string.Join(", ", scores));
Console.WriteLine($"Первый элемент: {scores[0]}");
Console.WriteLine($"Последний элемент: {scores[scores.Length - 1]}");

// Задача Г. Три наибольших числа
int[] numbers = { 12, 44, 7, 31, 58, 19, 26 };

Array.Sort(numbers);
Array.Reverse(numbers);

Console.WriteLine("Три наибольших числа:");

for (int i = 0; i < 3; i++) {
    Console.WriteLine(numbers[i]);
}