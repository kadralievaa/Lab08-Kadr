void CountDown(int n) {
    if (n == 0) {
        Console.WriteLine("Пуск!");
        return;
    }

    Console.WriteLine(n);
    CountDown(n - 1);
}

void CountUp(int n) {
    if (n == 0)
        return;

    CountUp(n - 1);
    Console.WriteLine(n);
}

int SumToN(int n) {
    Console.WriteLine($"Вход: {n}");

    if (n == 1)
        return 1;

    int result = n + SumToN(n - 1);

    Console.WriteLine($"Выход: {n}, result = {result}");
    return result;
}

void CountDownWithDepth(int n, int depth) {
    Console.WriteLine($"{new string(' ', depth * 2)}Вызов: n={n}");

    if (n == 0)
        return;

    CountDownWithDepth(n - 1, depth + 1);
}

void Broken(int n) {
    Broken(n + 1);
}

CountDown(3);
CountUp(3);
SumToN(4);
CountDownWithDepth(3, 0);
Broken(0); //


void CountDown(int n) {
    if (n == 0) {
        Console.WriteLine("Пуск!");
        return;
    }

    Console.WriteLine(n);
    CountDown(n - 1);
}

void CountUp(int n) {
    if (n == 0)
        return;

    CountUp(n - 1);
    Console.WriteLine(n);
}

int SumToN(int n) {
    Console.WriteLine($"Вход: {n}");

    if (n == 1)
        return 1;

    int result = n + SumToN(n - 1);

    Console.WriteLine($"Выход: {n}, result = {result}");
    return result;
}

void CountDownWithDepth(int n, int depth) {
    Console.WriteLine($"{new string(' ', depth * 2)}Вызов: n={n}");

    if (n == 0)
        return;

    CountDownWithDepth(n - 1, depth + 1);
}

int SumDigits(int n) {
    if (n < 10)
        return n;

    return (n % 10) + SumDigits(n / 10);
}

long Power(int baseNum, int exponent) {
    if (exponent == 0)
        return 1;

    return baseNum * Power(baseNum, exponent - 1);
}

Console.Write("Введите положительное целое число: ");
int number = int.Parse(Console.ReadLine()!);

Console.WriteLine($"Количество цифр: {CountDigits(number)}");
Console.WriteLine($"Сумма цифр: {SumDigits(number)}");
Console.WriteLine($"Максимальная цифра: {MaxDigit(number)}");
Console.Write("Цифры: ");
PrintDigits(number);
Console.WriteLine();

int CountDigits(int n) {
    if (n < 10)
        return 1;

    return 1 + CountDigits(n / 10);
}

int MaxDigit(int n) {
    if (n < 10)
        return n;

    return Math.Max(n % 10, MaxDigit(n / 10));
}

void PrintDigits(int n) {
    if (n < 10) {
        Console.Write(n);
        return;
    }

    PrintDigits(n / 10);
    Console.Write($" {n % 10}");
}