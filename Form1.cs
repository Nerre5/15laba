using System;
using System.Windows.Forms;

namespace laba15
{
    public partial class Form1 : Form
    {
        private int[] array;
        private int[] sortedArray;
        private int iterationCount;
        private Random rand;

        public Form1()
        {
            InitializeComponent();
            rand = new Random();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            labelStatus.Text = "Система активирована. Создайте массив данных";
            richTextBoxLog.Text = "";
            richTextBoxLog.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
            richTextBoxLog.ForeColor = System.Drawing.Color.FromArgb(100, 255, 100);
            labelStatus.BackColor = System.Drawing.Color.Gray;
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            array = new int[100];

            for (int i = 0; i < 100; i++)
            {
                array[i] = rand.Next(0, 200);
            }

            DisplayArray(array, listBoxArray);
            richTextBoxLog.Text = "✓ Массив данных успешно инициализирован (100 элементов)\n";
            labelStatus.Text = "Массив готов. Доступны операции сортировки и поиска";
        }

        private void DisplayArray(int[] arr, ListBox listBox)
        {
            listBox.Items.Clear();
            for (int i = 0; i < arr.Length; i++)
            {
                listBox.Items.Add($"[{i,3}] → {arr[i],4}");
            }
        }

        private int[] CopyArray(int[] source)
        {
            int[] dest = new int[source.Length];
            Array.Copy(source, dest, source.Length);
            return dest;
        }

        private int LinearSearch(int[] arr, int value, out int iterations)
        {
            iterations = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                iterations++;
                if (arr[i] == value)
                    return i;
            }
            return -1;
        }

        private void buttonLinearSearch_Click(object sender, EventArgs e)
        {
            if (array == null)
            {
                MessageBox.Show("Сначала создайте массив данных!");
                return;
            }

            if (!int.TryParse(textBoxSearchValue.Text, out int searchValue))
            {
                MessageBox.Show("Введите числовое значение для поиска!");
                return;
            }

            int iterations;
            int index = LinearSearch(array, searchValue, out iterations);

            richTextBoxLog.Text += "\n════════════════════════════════════════════════\n";
            richTextBoxLog.Text += "  ОПЕРАЦИЯ: Линейный поиск\n";
            richTextBoxLog.Text += $"  Цель: {searchValue}\n";
            richTextBoxLog.Text += $"  Итераций: {iterations}\n";
            richTextBoxLog.Text += index != -1
                ? $"  РЕЗУЛЬТАТ: Найден на позиции {index}\n"
                : "  РЕЗУЛЬТАТ: Элемент отсутствует\n";
            richTextBoxLog.Text += "════════════════════════════════════════════════\n";
            richTextBoxLog.ScrollToCaret();

            labelStatus.Text = index != -1
                ? $"Линейный поиск: {iterations} итераций, позиция {index}"
                : $"Линейный поиск: {iterations} итераций, элемент не найден";
        }

        private void BubbleSort(int[] arr, out int iterations)
        {
            iterations = 0;
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    iterations++;
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        private void buttonBubbleSort_Click(object sender, EventArgs e)
        {
            if (array == null)
            {
                MessageBox.Show("Сначала создайте массив данных!");
                return;
            }

            sortedArray = CopyArray(array);
            int iterations;
            BubbleSort(sortedArray, out iterations);

            DisplayArray(sortedArray, listBoxArray);
            richTextBoxLog.Text += "\n════════════════════════════════════════════════\n";
            richTextBoxLog.Text += "  ОПЕРАЦИЯ: Пузырьковая сортировка\n";
            richTextBoxLog.Text += $"  Количество итераций: {iterations}\n";
            richTextBoxLog.Text += $"  Теоретическая оценка: O(n²) ≈ {array.Length * array.Length}\n";
            richTextBoxLog.Text += "════════════════════════════════════════════════\n";
            richTextBoxLog.ScrollToCaret();

            labelStatus.Text = $"Пузырьковая сортировка завершена: {iterations} итераций";
        }

        private void SelectionSort(int[] arr, out int iterations)
        {
            iterations = 0;
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    iterations++;
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                if (minIndex != i)
                {
                    int temp = arr[i];
                    arr[i] = arr[minIndex];
                    arr[minIndex] = temp;
                }
            }
        }

        private void buttonSelectionSort_Click(object sender, EventArgs e)
        {
            if (array == null)
            {
                MessageBox.Show("Сначала создайте массив данных!");
                return;
            }

            sortedArray = CopyArray(array);
            int iterations;
            SelectionSort(sortedArray, out iterations);

            DisplayArray(sortedArray, listBoxArray);
            richTextBoxLog.Text += "\n════════════════════════════════════════════════\n";
            richTextBoxLog.Text += "  ОПЕРАЦИЯ: Сортировка выбором\n";
            richTextBoxLog.Text += $"  Количество итераций: {iterations}\n";
            richTextBoxLog.Text += $"  Теоретическая оценка: O(n²) ≈ {array.Length * array.Length}\n";
            richTextBoxLog.Text += "════════════════════════════════════════════════\n";
            richTextBoxLog.ScrollToCaret();

            labelStatus.Text = $"Сортировка выбором завершена: {iterations} итераций";
        }

        private int quickSortIterations = 0;

        private void QuickSort(int[] arr, int left, int right)
        {
            if (left >= right) return;

            int pivot = Partition(arr, left, right);
            QuickSort(arr, left, pivot - 1);
            QuickSort(arr, pivot + 1, right);
        }

        private int Partition(int[] arr, int left, int right)
        {
            int pivot = arr[right];
            int i = left - 1;

            for (int j = left; j < right; j++)
            {
                quickSortIterations++;
                if (arr[j] <= pivot)
                {
                    i++;
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }

            int temp2 = arr[i + 1];
            arr[i + 1] = arr[right];
            arr[right] = temp2;

            return i + 1;
        }

        private void buttonQuickSort_Click(object sender, EventArgs e)
        {
            if (array == null)
            {
                MessageBox.Show("Сначала создайте массив данных!");
                return;
            }

            sortedArray = CopyArray(array);
            quickSortIterations = 0;
            QuickSort(sortedArray, 0, sortedArray.Length - 1);

            DisplayArray(sortedArray, listBoxArray);
            richTextBoxLog.Text += "\n════════════════════════════════════════════════\n";
            richTextBoxLog.Text += "  ОПЕРАЦИЯ: Быстрая сортировка\n";
            richTextBoxLog.Text += $"  Количество итераций: {quickSortIterations}\n";
            richTextBoxLog.Text += $"  Теоретическая оценка: O(n log n) ≈ {array.Length * Math.Log(array.Length):F0}\n";
            richTextBoxLog.Text += "════════════════════════════════════════════════\n";
            richTextBoxLog.ScrollToCaret();

            labelStatus.Text = $"Быстрая сортировка завершена: {quickSortIterations} итераций";
        }

        private int BinarySearch(int[] arr, int value, out int iterations)
        {
            iterations = 0;
            int left = 0;
            int right = arr.Length - 1;

            while (left <= right)
            {
                iterations++;
                int mid = (left + right) / 2;

                if (arr[mid] == value)
                    return mid;
                else if (arr[mid] < value)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }

        private void buttonBinarySearch_Click(object sender, EventArgs e)
        {
            if (sortedArray == null)
            {
                MessageBox.Show("Сначала выполните сортировку массива!");
                return;
            }

            if (!int.TryParse(textBoxSearchValue.Text, out int searchValue))
            {
                MessageBox.Show("Введите числовое значение для поиска!");
                return;
            }

            int iterations;
            int index = BinarySearch(sortedArray, searchValue, out iterations);

            richTextBoxLog.Text += "\n════════════════════════════════════════════════\n";
            richTextBoxLog.Text += "  ОПЕРАЦИЯ: Бинарный поиск\n";
            richTextBoxLog.Text += $"  Цель: {searchValue}\n";
            richTextBoxLog.Text += $"  Итераций: {iterations}\n";
            richTextBoxLog.Text += $"  Теоретическая оценка: O(log n) = {Math.Log(sortedArray.Length, 2):F0}\n";
            richTextBoxLog.Text += index != -1
                ? $"  РЕЗУЛЬТАТ: Найден на позиции {index}\n"
                : "  РЕЗУЛЬТАТ: Элемент отсутствует\n";
            richTextBoxLog.Text += "════════════════════════════════════════════════\n";
            richTextBoxLog.ScrollToCaret();

            labelStatus.Text = index != -1
                ? $"Бинарный поиск: {iterations} итераций, позиция {index}"
                : $"Бинарный поиск: {iterations} итераций, элемент не найден";
        }

        private void labelStatus_Click(object sender, EventArgs e)
        {

        }
    }
}