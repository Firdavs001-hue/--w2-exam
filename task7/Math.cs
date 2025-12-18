using System;
namespace task7;

public class Math
{
    public const double PI = 3.14;
    public const double E = 2.71;
    public double Abs(double d)
    {
        if (d < 0)
        {
            return -1*d;
        }
        else
        {
            return d;
        }
    }

    public float Abs(float f)
    {
        if (f < 0)
        {
            return -1*f;
        }
        else
        {
            return f;
        }
    }

    public int Abs(int i)
    {
        if (i < 0)
        {
            return -1*i;
        }
        else
        {
            return i;
        }
    }

    public double Pow(double x, double y)
    {
        double z =1;
        for(int i=0; i<y; i++)
        {
            z = z * x;
        }
        return z;
    }

    public int Sqrt(int d)
    {
        return (int)System.Math.Sqrt(d);
    }

    public int Max(int val1, int val2)
    {
        if (val1 > val2)
        {
            return val1;
        }
        else
        {
            return val2;
        }
    }

    public int Min(int val1, int val2)
    {
        if (val1 < val2)
        {
            return val1;
        }
        else
        {
            return val2;
        }
    }


}
