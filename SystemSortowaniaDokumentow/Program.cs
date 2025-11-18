using static System.Runtime.InteropServices.JavaScript.JSType;

public interface IDokument
{
    string Tytul { get; }
    DateTime DataUtworzenia { get; }
    void Wyswietl();
}

public class Faktura : IDokument
{
    decimal Kwota;
    public string Tytul { get; }
    public DateTime DataUtworzenia { get; }
    public Faktura(decimal kwota, string tytul,string data)
    {
        Kwota = kwota;
        Tytul= tytul;
        DataUtworzenia = DateTime.Parse(data);
    }
    public void Wyswietl()
    {
        Console.WriteLine("Tytuł: " + Tytul);
        Console.WriteLine("Kwota: " + Kwota);
        Console.WriteLine("Data utworzenia: " + DataUtworzenia);
    }
}
public class Raport : IDokument
{
    string Autor;
    public string Tytul { get; }
    public DateTime DataUtworzenia { get; }
    public Raport(string autor, string tytul,string data)
    {
        Autor = autor;
        Tytul = tytul;
        DataUtworzenia = DateTime.Parse(data);
    }
    public void Wyswietl()
    {
        Console.WriteLine("Tytuł: " + Tytul);
        Console.WriteLine("Autor: " + Autor);
        Console.WriteLine("Data utworzenia: " + DataUtworzenia);
    }
}
public class Email : IDokument
{
    string Nadawca;
    public string Tytul { get; }
    public DateTime DataUtworzenia { get; }
    public Email(string nadawca, string tytul, string data)
    {
        Nadawca = nadawca;
        Tytul = tytul;
        DataUtworzenia = DateTime.Parse(data);
    }
    public void Wyswietl()
    {
        Console.WriteLine("Tytuł: " + Tytul);
        Console.WriteLine("Nadawca: " + Nadawca);
        Console.WriteLine("Data utworzenia: " + DataUtworzenia);
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        List<IDokument> lista = new List<IDokument>()
        {
            new Faktura(1000,"faktura","2024-11-22 12:33:21"),
            new Raport("autor","raport","2025-01-03 21:45:00"),
            new Email("nadawca","email","2022-10-12 13:22:01")
        };

        foreach (IDokument dokument in lista)
        {
            dokument.Wyswietl();
            Console.WriteLine("");
        }

        Console.WriteLine("");

        lista.Sort((x,y)=>x.DataUtworzenia.CompareTo(y.DataUtworzenia));
        foreach (IDokument dokument in lista)
        {
            dokument.Wyswietl();
            Console.WriteLine("");
        }
    }
}