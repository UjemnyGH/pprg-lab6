double[] nominaly = { 100, 50, 20, 10, 5, 2, 1 };

Console.WriteLine("Podaj kwote:");

double kwota;

while (!double.TryParse(Console.ReadLine(), out kwota) || !double.IsFinite(kwota) || kwota < 0) {
  Console.WriteLine("Podaj poprawna, nieujemna kwote:");
}

double pozostalo = RozmienZloto(kwota, nominaly);

Console.WriteLine($"Pozostala kwota: {pozostalo:F2}");

double RozmienZloto(double kwota, double[] nominaly) {
  const double epsilon = 0.000001;

  if (kwota < epsilon || nominaly.Length == 0) {
    return kwota;
  }

  int liczba = (int)Math.Floor((kwota + epsilon) / nominaly[0]);

  if (liczba > 0) {
    Console.WriteLine($"Nominal {nominaly[0]}: {liczba}");
  }

  double reszta = kwota - liczba * nominaly[0];

  if (reszta < epsilon) {
    reszta = 0;
  }

  return RozmienZloto(reszta, nominaly[1..]);
}
