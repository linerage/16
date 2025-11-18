using System;

public class Temperature
{
    public double Celsius { get; set; }

    public Temperature(double celsius)
    {
        Celsius = celsius;
    }
    public static bool operator >(Temperature t1, Temperature t2) => t1.Celsius > t2.Celsius;
    public static bool operator <(Temperature t1, Temperature t2) => t1.Celsius < t2.Celsius;

    public static bool operator ==(Temperature t1, Temperature t2)
    {
        if (t1 is null || t2 is null) return false;
        return t1.Celsius == t2.Celsius;
    }
    public static bool operator !=(Temperature t1, Temperature t2) => !(t1 == t2);

    public override bool Equals(object obj) => obj is Temperature other && this.Celsius == other.Celsius;
    public override int GetHashCode() => Celsius.GetHashCode();

    public override string ToString() => $"{Celsius}°C";
}
class Program
{
    static void Main()
    {
        var t1 = new Temperature(25);
        var t2 = new Temperature(30);
        Console.WriteLine(t1);     
        Console.WriteLine(t2 > t1); 
        Console.WriteLine(t1 == new Temperature(25)); 
    }
}