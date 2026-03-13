using System;

namespace PP_5._4
{
    public class Triangle
    {
        public double a;
        public double b;
        public double c;

        public Triangle(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }
        public bool IsValid()
        {
            return (a + b > c) && (a + c > b) && (b + c > a);
        }
        public void PrintSides()
        {
            Console.WriteLine($"Стороны треугольника: {a}, {b}, {c}");
        }
        public string GetSidesString()
        {
            return $"Стороны: {a}, {b}, {c}";
        }

        public string GetValidityString()
        {
            return IsValid() ? "Треугольник существует" : "Треугольник НЕ существует";
        }
    }
}