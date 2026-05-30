using System;

namespace _3
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("      ЛАБОРАТОРНАЯ РАБОТА №3: СОРТИРОВКИ           ");
                Console.WriteLine("==================================================");
                Console.WriteLine("Выберите алгоритм сортировки (с пошаговым выводом):");
                Console.WriteLine("1 - Пузырьковая (Bubble)");
                Console.WriteLine("2 - Вставками (Insertion)");
                Console.WriteLine("3 - Слиянием (Merge)");
                Console.WriteLine("4 - Выбором (Selection)");
                Console.WriteLine("5 - Быстрая (Quick)");
                Console.WriteLine("6 - Шейкерная (Shaker)");
                Console.WriteLine("0 - Выход");
                Console.WriteLine("--------------------------------------------------");
                Console.Write("Ваш выбор: ");

                string input = Console.ReadLine();
                if (!int.TryParse(input, out int choice)) continue;
                if (choice == 0) break;
                if (choice < 1 || choice > 6)
                {
                    Console.WriteLine("Неверный выбор. Нажмите любую клавишу...");
                    Console.ReadKey();
                    continue;
                }

                Console.Clear();
                Console.Write("Введите размер массива (рекомендуется 5-10 для наглядности): ");
                if (!int.TryParse(Console.ReadLine(), out int size) || size <= 0)
                {
                    Console.WriteLine("Некорректный размер. Нажмите любую клавишу...");
                    Console.ReadKey();
                    continue;
                }

                Random rnd = new Random();
                int[] arr = new int[size];
                for (int i = 0; i < size; i++)
                    arr[i] = rnd.Next(1, 101); 

                Console.WriteLine("\nИсходный массив:");
                PrintArray(arr);

                int[] copy = (int[])arr.Clone();

                Console.WriteLine("\n--- Пошаговый вывод ---");
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Пузырьковая сортировка:");
                        BubbleSortWithSteps(copy);
                        break;
                    case 2:
                        Console.WriteLine("Сортировка вставками:");
                        InsertionSortWithSteps(copy);
                        break;
                    case 3:
                        Console.WriteLine("Сортировка слиянием:");
                        MergeSortWithSteps(copy, 0, copy.Length - 1);
                        break;
                    case 4:
                        Console.WriteLine("Сортировка выбором:");
                        SelectionSortWithSteps(copy);
                        break;
                    case 5:
                        Console.WriteLine("Быстрая сортировка:");
                        QuickSortWithSteps(copy, 0, copy.Length - 1);
                        break;
                    case 6:
                        Console.WriteLine("Шейкерная сортировка:");
                        ShakerSortWithSteps(copy);
                        break;
                }

                Console.WriteLine("\nКонечный отсортированный массив:");
                PrintArray(copy);

                Console.WriteLine("\n--------------------------------------------------");
                Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
                Console.ReadKey();
            }
        }

        static void PrintArray(int[] arr)
        {
            Console.WriteLine(string.Join(" ", arr));
        }

        static void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }

        static void BubbleSortWithSteps(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        Swap(ref arr[j], ref arr[j + 1]);
                        swapped = true;
                        Console.Write("Обмен: ");
                        PrintArray(arr);
                    }
                }
                if (!swapped) break;
                Console.WriteLine($"--- Конец прохода {i + 1} ---");
            }
        }

        static void InsertionSortWithSteps(int[] arr)
        {
            int n = arr.Length;
            for (int i = 1; i < n; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
                Console.Write("Вставка элемента: ");
                PrintArray(arr);
            }
        }

        static void MergeSortWithSteps(int[] arr, int left, int right)
        {
            if (left < right)
            {
                int mid = (left + right) / 2;
                MergeSortWithSteps(arr, left, mid);
                MergeSortWithSteps(arr, mid + 1, right);
                MergeAndPrint(arr, left, mid, right);
            }
        }

        static void MergeAndPrint(int[] arr, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;
            int[] L = new int[n1];
            int[] R = new int[n2];

            for (int i = 0; i < n1; i++) L[i] = arr[left + i];
            for (int j = 0; j < n2; j++) R[j] = arr[mid + 1 + j];

            int i1 = 0, i2 = 0, k = left;
            while (i1 < n1 && i2 < n2)
            {
                if (L[i1] <= R[i2])
                    arr[k++] = L[i1++];
                else
                    arr[k++] = R[i2++];
            }
            while (i1 < n1) arr[k++] = L[i1++];
            while (i2 < n2) arr[k++] = R[i2++];

            Console.Write($"Слияние отрезков [{left}..{mid}] и [{mid + 1}..{right}]: ");
            PrintArray(arr);
        }

        static void SelectionSortWithSteps(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                    if (arr[j] < arr[minIdx]) minIdx = j;
                if (minIdx != i)
                {
                    Swap(ref arr[i], ref arr[minIdx]);
                    Console.Write($"Обмен местами {arr[i]} и {arr[minIdx]}: ");
                    PrintArray(arr);
                }
            }
        }

        static void QuickSortWithSteps(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pi = PartitionAndPrint(arr, low, high);
                QuickSortWithSteps(arr, low, pi - 1);
                QuickSortWithSteps(arr, pi + 1, high);
            }
        }

        static int PartitionAndPrint(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                if (arr[j] <= pivot)
                {
                    i++;
                    Swap(ref arr[i], ref arr[j]);
                }
            }
            Swap(ref arr[i + 1], ref arr[high]);
            Console.Write($"Разделение по pivot={pivot}: ");
            PrintArray(arr);
            return i + 1;
        }

        static void ShakerSortWithSteps(int[] arr)
        {
            int left = 0;
            int right = arr.Length - 1;
            bool swapped = true;
            int pass = 1;
            while (swapped)
            {
                swapped = false;
                for (int i = left; i < right; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        Swap(ref arr[i], ref arr[i + 1]);
                        swapped = true;
                    }
                }
                if (!swapped) break;
                Console.Write($"Проход {pass} (→): ");
                PrintArray(arr);
                right--;
                for (int i = right; i > left; i--)
                {
                    if (arr[i] < arr[i - 1])
                    {
                        Swap(ref arr[i], ref arr[i - 1]);
                        swapped = true;
                    }
                }
                left++;
                Console.Write($"Проход {pass} (←): ");
                PrintArray(arr);
                pass++;
            }
        }
    }
}