// === Часть 1 ===

int[] numbers = [7, 14, 3, 25, 9, 18];

int[] target = [7, 18, 0];
for (int i = 0; i < target.Length; i++)
{
    int result = FindLinear(numbers, target[i], out int iterat);

    if (result != -1) Console.WriteLine($"Результат найден: {result}");
    else Console.WriteLine("Результат не найден");


    // === Часть 2 ===

    Console.WriteLine($"Проверок: {iterat}\n");
}
// Чем раньше в списке будет в списке,тем раньше будет завершён поиск. Если элемента в списке нет, либо он последний.

// === Часть 3 ===

int[] numberz = [3, 7, 12, 18, 25, 31, 42, 50, 64];

int turget = 42;int risult = FindBinary(numberz, turget, out int iter);

Console.WriteLine(numberz[risult]);
Console.WriteLine(iter);

// === Часть 3 ===

int FindBinary(int[] numbers,int target,out int check)
{
    int left = 0;
    int right = numbers.Length - 1;
    int mid;
    check = 0;

    while (left <= right)
    {
        check++;
        mid = left + (right - left) / 2;

        if (numbers[mid] == target)
        {
            return mid;
        }
        else if (target > mid)
        {
            left += mid;
        }
        else if (target < mid)
        {
            right -= mid;
        }
    }

    return -1; 
}

int FindLinear(int[] numbers, int target,out int checks)
{
    checks = 0;
    for (int i = 0; i < numbers.Length; i++)
    {
        checks=i+1;
        if (numbers[i] == target)
        {
            return numbers[i];
        }
    }
    return -1;
}