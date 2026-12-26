// zad1

// string[] days = { "pn", "vt", "sr", "ch", "pt", "sb", "vs"};
// for (int i = days.Length - 1; i >= 0; i--) {
//     Console.WriteLine($"{i}: {days[i]}");
// }

// double[] temps = { -3.4, -1.0, 0.5, 2.3, -4.2, 1.8, 3.0};
// foreach (double t in temps) {
//     Console.WriteLine(t + " ");
// }
// Console.WriteLine();

// zad 2

// int[] prices = { 120, 45, 300, 80, 15, 210 };
// int sum = 0;
// int count = 0;
// foreach (int price in prices) {
//     sum = price + sum;
//     if (price > 100)
//         count++;
// }
// double sr = (double)sum / prices.Length;
// Console.WriteLine($"summ: {sum}");
// Console.WriteLine($"sr.cen: {sr:F2}");
// Console.WriteLine($"tovar > 100: {count}");

// zad 3

// int[] prices = { 120, 45, 300, 80, 15, 210 };
// int minprice = prices[0];
// int maxprice = prices[0];
// int maxind = 0;

// for (int i = 1; i < prices.Length; i++) {
//     if (prices[i] < minprice)
//         minprice = prices[i];
//     if (prices[i] > maxprice) {
//         maxprice = prices[i];
//         maxind = i;
//     }
// }
// Console.WriteLine($"min = {minprice}");
// Console.WriteLine($"maxind = {maxprice}");

// zad4

// int[] balanc = { 100, -50, 20, -5, 0, 75 };
// for (int i = 0; i < balanc.Length; i++) {
//     if (balanc[i] < 0)
//         balanc[i] = 0;
// }
// foreach (int a in balanc) {
//     Console.Write(a + " ");
// }
// Console.WriteLine();


// zad5

// int[] numbers = new int[5];
// for (int i = 0; i < numbers.Length; i++) {
//     Console.Write($"vvedite chislo {i + 1}: ");
//     numbers[i] = int.Parse(Console.ReadLine()!);
// }
// int count = 0;
// Console.Write("v obrantom: ");

// for (int i = numbers.Length - 1; i >= 0; i--) {
//     Console.Write(numbers[i] + " ");
//     if (numbers[i] % 2 == 0)
//         count++;
// }

// Console.WriteLine();
// Console.WriteLine($"4etnih: {count}");

// zad6

// string[] names = { "anna", "andrey", "oleg", "reper" };
// Console.Write("vvedite imya: ");
// string imya = Console.ReadLine()!;
// int foundIndex = -1;
// for (int i = 0; i < names.Length; i++) {
//     if (names[i] == imya) {
//         foundIndex = i;
//         break;
//     }
// }
// if (foundIndex != -1)
//     Console.WriteLine($"naydeno ind: {foundIndex}");
// else
//     Console.WriteLine("ne naydeno");


int[] ocenki = { 5, 3, 4, 3, 3, 3, 5};
Console.Write("ocenki: ");
foreach (int i in ocenki) {
    Console.Write(i + " ");
}
Console.WriteLine();

int summa = 0;
int max = ocenki[0];
int min = ocenki[0];
int dvoyki = 0;
int pyat = 0;

foreach (int ocenka in ocenki) {
    summa = summa + ocenka;
    if (ocenka > max) max = ocenka;
    if (ocenka < min) min = ocenka;
    if (ocenka == 2) dvoyki++;
    if (ocenka == 5) pyat++;
}

double sr = (double)summa / ocenki.Length;

Console.WriteLine($"sr ocenka: {sr:F2}");
Console.WriteLine($"max: {max}, min: {min}");
Console.WriteLine($"dvoek: {dvoyki}, pyat: {pyat}");

if (sr >= 4.5) Console.WriteLine("otl");
else if (sr >= 3.5) Console.WriteLine("hor");
else Console.WriteLine("zadumaysya");
