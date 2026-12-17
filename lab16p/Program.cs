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

Console.WriteLine(risult);
Console.WriteLine(iter);

// === Часть 4 ===

int[] data = new int[1000];

for (int i = 0; i < data.Length; i++)
{
    data[i] = i * 3;   
}

int[] targets = [0, 1497, 2997, 1];int[] res_ln = new int[5]; int[] res_bin = new int[5];int[] check_ln = new int[5]; int[] check_bin = new int[5];

for (int i = 0;i<target.Length;i++){

    res_ln[i] = FindLinear(data, targets[i], out check_ln[i]);
    res_bin[i] = FindBinary(data, targets[i], out check_bin[i]);
}

Console.WriteLine($"\nПервый элемент: ln{check_ln[0]}| bin{check_bin[0]}");
Console.WriteLine($"    Середина: ln{check_ln[1]}| bin{check_bin[1]}");
Console.WriteLine($"      Конец: ln{check_ln[2]}| bin{check_bin[2]}");
Console.WriteLine($"    Вне списка: ln{check_ln[3]}| bin{check_bin[3]}");//настолько вне списка,что не хочет отображать корректно шаги

//Потому что бинарный поиск предполагает, что искомый элемент будет либо меньше, либо больше, либо равен центральному, если список не будет отсортирован, то поиска не случится. 

// === Часть 5 ===

int[] sorted = [50, 10, 40, 20, 30];
List<int> values = [10, 20, 30, 40];

//1. 2 2. |2. -1 -3 (не совпадает). |3. 2 -1. |4. Выдаёт -1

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
            return numbers[mid];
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