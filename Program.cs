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