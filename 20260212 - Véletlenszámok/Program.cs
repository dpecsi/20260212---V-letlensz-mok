namespace _20260212___Véletlenszámok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random r = new Random();
            for (int i = 0; i < 10; i++)
            {
                //double szám = r.Next(100, 10100) / 100.0;
                double szám = r.NextDouble() * 100 + 1;
                if (i == 9)
                {
                    Console.Write("{0:f2}", szám);
                }
                else
                {
                    Console.Write("{0:f2}; ", szám);
                }
            }
            Console.ReadLine();
        }
    }
}
