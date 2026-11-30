
bool tilf = false;
int sukker = 0;
bool mælk = false;

static bool Ask(string text)
{ 
    while (true)
    {
        string svar;
        Console.WriteLine($"{text}");
        try
        {
        svar = Console.ReadLine() ?? "";
        }
        catch (Exception)
        {
            Console.WriteLine("invalidt input");
            continue;
        }
         
        if (svar == "ja")
        {  
            return true;
        }
        else if (svar == "nej")
        {
            return false;
        }
        else
        {
            Console.WriteLine("invalidt input");
            continue;
        }
    }
}

Console.WriteLine("Hæld vand i elkedlen");

if (!Ask("Er stikket sat i? (ja/nej): "))
{
    Console.WriteLine("Sæt stikket i stikkontakten");
}

if (!Ask("Har du en ren kop(ja/nej)"))
{
    Console.WriteLine("Tøm og rengør din kop");
}

Console.WriteLine("Tænd elkedlen og kog vandet");
// vandet koger//
Console.WriteLine("Hæld det kogende vand i koppen");

if (Ask("Skal du have mælk i din te(ja/nej)"))
{
    mælk = true;
    tilf = true;
}

if (Ask("vil du have sukker i din te(ja/nej)"))
{
    while(true){
        Console.WriteLine("hvor meget sukker vil du have i din te (1/2/3) teskufulde");
        try
        {
            sukker = int.Parse(Console.ReadLine() ?? "");
        }
        catch (Exception)
        {
            Console.WriteLine("not int invalidt input");
            continue;
        }

        if (sukker < 1 | sukker > 3)
        {
            Console.WriteLine("invalidt input");
        }
        else
        {
            break;
        }
    }
    tilf = true;
}

// styrke af te//
Console.WriteLine("læg te posen i vandet og vendt");
// wait timer//
Console.WriteLine("Fjern posen");

if (mælk)
{
    Console.WriteLine("Tilføj 20ml mælk til teen");
}

if (sukker > 0)
{
    Console.WriteLine($"tilføj {sukker} teskefulde sukker til teen");
}

if (tilf)
{
    Console.WriteLine("Rør i teen");
}

Console.WriteLine("så er teen klar");