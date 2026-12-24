using System.Linq;

Console.WriteLine("Podaj tekst:");

string tekst = Console.ReadLine() ?? "";

string znormalizowany = NormalizujNapis(tekst);
string odwrocony = OdwrocNapis(znormalizowany);
bool palindrom = CzyPalindrom(znormalizowany);

Console.WriteLine($"Znormalizowany: {znormalizowany}");
Console.WriteLine($"Odwrocony: {odwrocony}");
Console.WriteLine($"Czy palindrom: {(palindrom ? "Tak" : "Nie")}");

string NormalizujNapis(string tekst) {
  return new string(tekst
    .Where(char.IsLetterOrDigit)
    .Select(char.ToLowerInvariant)
    .ToArray());
}

string OdwrocNapis(string tekst) {
  if (tekst.Length <= 1) {
    return tekst;
  }

  return tekst[^1] + OdwrocNapis(tekst[..^1]);
}

bool CzyPalindrom(string tekst) {
  return SprawdzPalindrom(tekst, 0, tekst.Length - 1);
}

bool SprawdzPalindrom(string tekst, int lewy, int prawy) {
  if (lewy >= prawy) {
    return true;
  }

  if (tekst[lewy] != tekst[prawy]) {
    return false;
  }

  return SprawdzPalindrom(tekst, lewy + 1, prawy - 1);
}
