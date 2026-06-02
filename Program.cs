namespace Class_0602_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student p1 = new Student(60, 75);

            Console.WriteLine(p1.Mid);
            Console.WriteLine(p1.Final);

            Student p2 = new Student(78, 68);

            Console.WriteLine(p2.Mid);
            Console.WriteLine(p2.Final);
            Console.WriteLine("----------------");

            Console.WriteLine((p1.Mid + p2.Mid) / 2);
            Console.WriteLine((p1.Final + p2.Final) / 2);
        }
    }
}