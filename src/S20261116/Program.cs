using System.Text;

namespace S20261116;

public class Program
{
    static void Main(string[] args)
    {
        string lol = " l o l p l ";
        Console.WriteLine(Palindrom(lol));
        Console.WriteLine(Rev(lol));
    }

    static public void stringsOut(string x)
    {
        Console.WriteLine(x.Length);
        Console.WriteLine(x[21]);
        Console.WriteLine(x.CompareTo(x + "34"));
        Console.WriteLine(x.Substring(21));
        Console.WriteLine(x.Contains("u"));
        Console.WriteLine(x.IndexOf("m"));
        Console.WriteLine(x.LastIndexOf("m"));
        Console.WriteLine(x.StartsWith("S"));
        Console.WriteLine(x.EndsWith("s"));
        Console.WriteLine(x.ToLower());
        Console.WriteLine(x.ToUpper());
        Console.WriteLine(x.Insert(2, "L"));
        Console.WriteLine(x.PadLeft(27));
        Console.WriteLine(x.PadRight(27));
        Console.WriteLine(x.Trim());
        Console.WriteLine(x.TrimStart());
        Console.WriteLine(x.TrimEnd());
        return;
    }

    static public string Rev(string x)
    {
        var temp = new StringBuilder();

        for (int i = x.Length - 1, j = 0; i >= 0; i--, j++)
        {
            temp.Append(x[i]);
        }
        return temp.ToString();
    }

    static public void RevOut(string x)
    {
        Console.WriteLine(Rev(x));
    }

    static public bool Palindrom(string x)
    {
        string temp = Rev(x);
        return temp == x;
    }
}

