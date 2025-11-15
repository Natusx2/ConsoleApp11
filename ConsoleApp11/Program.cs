using ConsoleApp11;
namespace ConsoleApp11
{
    class Square
    {
        public int A
        {
            get { return A; }
            set
            {
                if (A > 0)
                    A = value;
                else
                    Console.WriteLine("Side cant be negative");
            }
        }
        public Square() : this(0) { }
        public Square(int a)
        {
            this.A = a;
        }
        public override string ToString()
        {
            return $"Side of square: {A}";
        }
        public static Square operator --(Square s)
        {
            if(s.A>0)
            s.A--;
            else
                Console.WriteLine("Side cant be negative");
            return s;
        }
        public static Square operator ++(Square s)
        {
            s.A++;
            return s;
        }
    }
    class Rectangle
    {
        public int A1
        {
            get { return A1; }
            set
            {
                if (A1 > 0)
                    A1 = value;
                else
                    Console.WriteLine("Side cant be negative");
            }
        }
        public int B1
        {
            get { return B1; }
            set
            {
                if (B1 > 0)
                    B1 = value;
                else
                    Console.WriteLine("Side cant be negative");
            }
        }
        public Rectangle() : this(0, 0) { }
        public Rectangle(int a, int b)
        {
            this.A1= a;
            this.B1= b;
        }
        public override string ToString() 
        {
            return $"First side of rectangle: {A1}; Second sie of rectangle: {B1}";
        }
    }
}
    internal class Program
    {
        static void Main(string[] args)
        {
        Square s1 = new Square(5);
        Console.WriteLine(s1);
        s1++;
        Console.WriteLine(s1);


        }
}
