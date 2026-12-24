using System.Linq;

int[] ekwipunek = { 120, 45, 80, 250, 15, 90, 300, 45 };

Console.WriteLine("Podaj minimalna wartosc:");

int prog;

while (!int.TryParse(Console.ReadLine(), out prog) || prog < 0) {
  Console.WriteLine("Podaj poprawna, nieujemna liczbe:");
}

int[] przefiltrowane = FiltrujEkwipunek(ekwipunek, prog);

if (przefiltrowane.Length == 0) {
  Console.WriteLine("Brak elementow spelniajacych warunek.");
}
else {
  Console.WriteLine($"Elementy: {string.Join(", ", przefiltrowane)}");
  Console.WriteLine($"Suma: {przefiltrowane.Sum()}");
  Console.WriteLine($"Minimum: {przefiltrowane.Min()}");
  Console.WriteLine($"Maksimum: {przefiltrowane.Max()}");
  Console.WriteLine($"Srednia: {przefiltrowane.Average()}");
  Console.WriteLine($"Liczba elementow: {przefiltrowane.Count()}");
}

int[] FiltrujEkwipunek(int[] tablica, int prog) {
  return tablica
    .Where(wartosc => wartosc >= prog)
    .OrderByDescending(wartosc => wartosc)
    .ToArray();
}
