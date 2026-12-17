using System.Security.Cryptography;

namespace Lab_14
{
    class Lekarstvo
    {
        private string name_lekarstva;
        private string proizvoditel;
        private decimal price;

        public string Name_lekarstva
        {
            get => name_lekarstva;
        }

        public string Proizvoditel
        {
            get => proizvoditel;
        }

        public decimal Price
        {
            get => price;
        }

        public Lekarstvo()
        {
            name_lekarstva = "";
            proizvoditel = "";
            price = 0.0m;
        }

        public Lekarstvo(string name, string pr, decimal p)
        {
            name_lekarstva = name;
            proizvoditel = pr;
            price = p;
        }

        public override string ToString()
        {
            return $"Наименование лекарства: {Name_lekarstva}, производитель: {Proizvoditel}, цена: {Price}";
        }

        public static Lekarstvo operator +(Lekarstvo l1, Lekarstvo l2)
        {
            if (l1.Name_lekarstva == l2.Name_lekarstva && l1.Proizvoditel == l2.Proizvoditel)
            {
                return new Lekarstvo(l1.Name_lekarstva, l1.Proizvoditel, l1.Price + l2.Price);
            }
            else
            {
                throw new InvalidOperationException("Некорректность");
            }
        }

        public static Lekarstvo operator +(Lekarstvo l1, decimal m)
        {
            return new Lekarstvo(l1.Name_lekarstva, l1.Proizvoditel, l1.Price + m);
        }

        public static bool operator ==(Lekarstvo l1, Lekarstvo l2)
        {
            if(l1 is null)
            {
                return l2 is null;
            }
            return l1.Equals(l2);
        }

        public static bool operator !=(Lekarstvo l1, Lekarstvo l2)
        {
            return !(l1 == l2);
        }

        public new static bool Equals(object objA, object objB)
        {
            return objA == objB || (objA != null && objB != null && objA.Equals(objB));
        }

        public override bool Equals(object? obj)
        {
            if(obj == null || !(obj is Lekarstvo))
            {
                return false;
            }
            else
            {
                Lekarstvo l = (Lekarstvo) obj;
                return Proizvoditel == l.Proizvoditel && Name_lekarstva == l.Name_lekarstva && Price == l.Price;
            }
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name_lekarstva, Proizvoditel, Price);
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("УПП День 11");
            Lekarstvo l1 = new Lekarstvo();
            Lekarstvo l2 = new Lekarstvo("Names", "Proizv", 1234m);
            Lekarstvo l3 = new Lekarstvo("JArmet", "Prv", 124m);
            Lekarstvo l4 = new Lekarstvo("N", "Pzv", 14m);
            Lekarstvo l5 = new Lekarstvo("Names", "Proizv", 12m);
            Lekarstvo l6 = new Lekarstvo("Names", "Proizv", 1234m);
            Lekarstvo nullLek = null;

            Console.WriteLine("Демонстрация перегрузки операций");
            Console.WriteLine(l2 + l5);
            Console.WriteLine(l1 + 990m);

            try
            {
                Console.WriteLine(l1 + l2);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine();

            Console.WriteLine("КПиЯП ЛР№14");

            Console.WriteLine("== и !=");
            Console.WriteLine("Разные поля");
            Console.WriteLine($" == {l2 == l5}");
            Console.WriteLine($" != {l2 != l5}");
            Console.WriteLine("Одинаковые поля, разные экземпляры");
            Console.WriteLine($" == {l2 == l6}");
            Console.WriteLine($" != {l2 != l6}");
            Console.WriteLine("С null");
            Console.WriteLine($"l2 == null: {l2 == nullLek}");
            Console.WriteLine($"null == l2: {nullLek == l2}");
            Console.WriteLine($"null == null: {nullLek == nullLek}");
            Console.WriteLine($"l2 != null: {l2 != nullLek}");
            Console.WriteLine($"null != null: {nullLek != nullLek}");
            Console.WriteLine("Тот же экземпляр");
            Console.WriteLine($"l2 == l2: {l2 == l2}");
            Console.WriteLine();

            Console.WriteLine("Equals(object?)");
            Console.WriteLine($"l2.Equals(l5): {l2.Equals(l5)}");
            Console.WriteLine($"l2.Equals(l6): {l2.Equals(l6)}");
            Console.WriteLine($"l2.Equals(l2): {l2.Equals(l2)}");
            Console.WriteLine($"l2.Equals(null): {l2.Equals(nullLek)}");
            Console.WriteLine($"l2.Equals(\"строка\"): {l2.Equals("строка")}");
            Console.WriteLine();

            Console.WriteLine("Equals(object, object)");
            Console.WriteLine($"l2, l5: {Lekarstvo.Equals(l2, l5)}");
            Console.WriteLine($"l2, l6: {Lekarstvo.Equals(l2, l6)}");
            Console.WriteLine($"l2, null: {Lekarstvo.Equals(l2, nullLek)}");
            Console.WriteLine($"null, l2: {Lekarstvo.Equals(nullLek, l2)}");
            Console.WriteLine($"null, null: {Lekarstvo.Equals(nullLek, nullLek)}");
            Console.WriteLine($"object.Equals(l2, l6): {object.Equals(l2, l6)}");
            Console.WriteLine();

            Console.WriteLine("ReferenceEquals");
            Console.WriteLine($"l2, l6: {ReferenceEquals(l2, l6)}");
            Console.WriteLine($"l2, l2: {ReferenceEquals(l2, l2)}");
            Console.WriteLine($"l2, null: {ReferenceEquals(l2, nullLek)}");
            Console.WriteLine($"null, null: {ReferenceEquals(nullLek, nullLek)}");
            Console.WriteLine();

            Console.WriteLine("GetHashCode");
            Console.WriteLine($"l2: {l2.GetHashCode()}");
            Console.WriteLine($"l6: {l6.GetHashCode()}");
            Console.WriteLine($"l5: {l5.GetHashCode()}");
            Console.WriteLine($"l2.Equals(l6): {l2.Equals(l6)}");
            Console.WriteLine($"l2 и l6 хеши совпадают: {l2.GetHashCode() == l6.GetHashCode()}");
            Console.WriteLine($"l2.Equals(l5): {l2.Equals(l5)}");
            Console.WriteLine($"l2 и l5 хеши совпадают: {l2.GetHashCode() == l5.GetHashCode()}");
            Console.WriteLine();
        }
    }
}
