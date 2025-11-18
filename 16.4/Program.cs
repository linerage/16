using System;

public class Book
{
    private string[] chapters;

    public Book()
    {
        chapters = new string[10]; 
    }
    public string this[int index]
    {
        get
        {
            if (index >= 0 && index < chapters.Length && chapters[index] != null)
                return chapters[index];
            return string.Empty;
        }
        set
        {
            if (index >= 0 && index < chapters.Length)
                chapters[index] = value;
        }
    }
    public override string ToString()
    {
        string result = "";
        for (int i = 0; i < chapters.Length; i++)
        {
            if (!string.IsNullOrEmpty(chapters[i]))
            {
                result += $"{i + 1}. {chapters[i]}\n";
            }
        }
        return result.Trim(); 
    }
}
class Program
{
    static void Main()
    {
        var book = new Book();
        book[0] = "Введение";
        book[1] = "Глава 1";

        Console.WriteLine(book[0]); 
        Console.WriteLine(book);                                      
    }
}