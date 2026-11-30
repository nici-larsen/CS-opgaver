string produktNavn = "Trådløs tastatur";

decimal  prisEksiMoms = 799.00m;
decimal  momsSats = 0.25m;

decimal momsBeloeb = prisEksiMoms * momsSats;
decimal prisInkMoms = prisEksiMoms + momsBeloeb;

Console.WriteLine("==============================");
Console.WriteLine("         PRISBEREGNER"         );
Console.WriteLine("==============================");
Console.WriteLine($"Produkt: {produktNavn}");
Console.WriteLine($"pris ekskl. moms: {prisEksiMoms} kr.");
Console.WriteLine($"Moms:{momsBeloeb:N2} kr.");
Console.WriteLine($"Pris inkl. moms: {prisInkMoms:N2} kr.");
Console.WriteLine("==============================");