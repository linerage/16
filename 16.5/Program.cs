using System;

public class Vector
{
    private double[] coordinates;

    public Vector(params double[] coords)
    {
        coordinates = coords;
    }
    public static double operator *(Vector v1, Vector v2)
    {
        double result = 0;
        for (int i = 0; i < v1.coordinates.Length; i++)
        {
            result += v1.coordinates[i] * v2.coordinates[i];
        }
        return result;
    }
    public double this[int index]
    {
        get => coordinates[index];
        set => coordinates[index] = value;
    }
    public override string ToString()
    {
        return $"({string.Join(", ", coordinates)})";
    }
}
class Program
{
    static void Main()
    {
        var v1 = new Vector(1, 2, 3);
    }
}