using System.Drawing;

namespace Operator
{
    class Rectangle
    {
        private int a1;
        public int A1
        {
            get { return a1; }
            set
            {
                if (value > 0)
                    a1 = value;
                else
                    Console.WriteLine("Side cant be negative");
            }
        }
        private int b1;
        public int B1
        {
            get { return b1; }
            set
            {
                if (value > 0)
                    b1 = value;
                else
                    Console.WriteLine("Side cant be negative");
            }
        }
        public Rectangle() : this(1, 1) { }
        public Rectangle(int a, int b)
        {
            this.A1 = a;
            this.B1 = b;
        }
        public override string ToString()
        {
            return $"First side of rectangle: {A1}; Second side of rectangle: {B1}";
        }
        public override bool Equals(object? obj)
        {
            return obj is Rectangle rec &&
                    A1 == rec.A1 &&
                    B1 == rec.B1;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(A1, B1);
        }
        public static Rectangle operator --(Rectangle r)
        {
            if (r.A1 > 0 && r.B1 > 0)
            {
                r.A1--;
                r.B1--;
            }
            else
                Console.WriteLine("Side cant be negative");
            return r;
        }
        public static Rectangle operator ++(Rectangle r)
        {
            r.A1++;
            r.B1++;
            return r;
        }
        public static Rectangle operator +(Rectangle r1, Rectangle r2)
        {
            Rectangle newRec = new Rectangle()
            {
                A1 = r1.A1 + r2.A1,
                B1 = r1.B1 + r2.B1
            };
            return newRec;
        }
        public static Rectangle operator -(Rectangle r1, Rectangle r2)
        {
            Rectangle newRec = new Rectangle();

            if (r1.A1 > r2.A1 && r1.B1 > r2.B1)
            {
                newRec.A1 = r1.A1 - r2.A1;
                newRec.B1 = r1.B1 - r2.B1;
            }
            else
                throw new Exception("Cant be negative");

            return newRec;
        }
        public static Rectangle operator *(Rectangle r1, Rectangle r2)
        {
            Rectangle newRec = new Rectangle()
            {
                A1 = r1.A1 * r2.A1,
                B1 = r1.B1 * r2.B1
            };
            return newRec;
        }
        public static Rectangle operator /(Rectangle r1, Rectangle r2)
        {
            Rectangle newRec = new Rectangle()
            {
                A1 = r1.A1 / r2.A1,
                B1 = r1.B1 / r2.B1
            };
            return newRec;
        }
        public static bool operator ==(Rectangle r1, Rectangle r2)
        {
            return r1.Equals(r2);
        }
        public static bool operator !=(Rectangle r1, Rectangle r2)
        {
            return !(r1 == r2);
        }
        public static bool operator >(Rectangle r1, Rectangle r2)
        {
            return r1.A1 + r1.B1 > r2.A1 + r2.B1;
        }
        public static bool operator <(Rectangle r1, Rectangle r2)
        {
            return r1.A1 + r1.B1 < r2.A1 + r2.B1;
        }
        public static bool operator >=(Rectangle r1, Rectangle r2)
        {
            return r1.A1 + r1.B1 >= r2.A1 + r2.B1;
        }
        public static bool operator <=(Rectangle r1, Rectangle r2)
        {
            return r1.A1 + r1.B1 <= r2.A1 + r2.B1;
        }
        public static bool operator true(Rectangle r)
        {
            return r.A1 > 0 && r.B1 > 0;
        }

        public static bool operator false(Rectangle r)
        {
            return r.A1 < 0 && r.B1 < 0;
        }
        public static explicit operator int(Rectangle r)
        {
            return r.A1 * r.B1;
        }
        public static explicit operator Square(Rectangle r)
        {
            return new Square(r.A1 + r.B1);
        }
    }
    class Square
    {
        private int a;
        public int A
        {
            get { return a; }
            set
            {
                if (value > 0)
                    a = value;
                else
                    throw new Exception("Side cant be negative");
            }
        }
        public Square() : this(1) { }
        public Square(int a)
        {
            this.A = a;
        }
        public override string ToString()
        {
            return $"Side of square: {A}";
        }
        public override bool Equals(object? obj)
        {
            return obj is Square square &&
                   A == square.A;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(A);
        }
        public static explicit operator int(Square s)
        {
            return s.A * s.A;
        }

        public static Square operator --(Square s)
        {
            if (s.A > 0)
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
        public static Square operator +(Square s1, Square s2)
        {
            Square newSquare = new Square()
            {
                A = s1.A + s2.A
            };
            return newSquare;
        }
        public static Square operator -(Square s1, Square s2)
        {
            Square newSquare = new Square();
           
            if (s1.A > s2.A)
                newSquare.A = s1.A - s2.A;
            else
                throw new Exception("Cant be negative");
      
            return newSquare;
        }
        public static Square operator *(Square s1, Square s2)
        {
            Square newSquare = new Square()
            {
                A = s1.A * s2.A 
            };
            return newSquare;
        }
        public static Square operator /(Square s1, Square s2)
        {
            Square newSquare = new Square()
            {
                A = s1.A / s2.A
            };
            return newSquare;
        }
        public static bool operator ==(Square s1, Square s2)
        {
            return s1.Equals(s2);
        }
        public static bool operator !=(Square s1, Square s2)
        {
            return !(s1 == s2);
        }
        public static bool operator >(Square s1, Square s2)
        {
            return s1.A > s2.A;
        }
        public static bool operator <(Square s1, Square s2)
        {
            return s1.A < s2.A;
        }
        public static bool operator >=(Square s1, Square s2)
        {
            return s1.A >= s2.A;
        }
        public static bool operator <=(Square s1, Square s2)
        {
            return s1.A <= s2.A;
        }
        public static bool operator true(Square s)
        {
            return s.A > 0;
        }

        public static bool operator false(Square s)
        {
            return s.A < 0;
        }
        public static implicit operator Rectangle(Square s)
        {
            return new Rectangle(s.A, s.A+10);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Square s1 = new Square(11);
            Console.WriteLine(s1);
            s1++;
            Console.WriteLine(s1);
            Square s2 = new Square(10);
            Console.WriteLine($"+: {s1 + s2}");
            Console.WriteLine($"-: {s1 - s2}");
            Console.WriteLine($"*: {s1 * s2}");
            Console.WriteLine($"/: {s1 / s2}");
            Rectangle r1 = new Rectangle(1, 1);
            Rectangle r2 = new Rectangle(1, 1);
            if(r1 == r2)
                Console.WriteLine(true);
            else
                Console.WriteLine(false);
        }
    }
}
