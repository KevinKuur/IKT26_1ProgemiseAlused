namespace ArrayString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple");

            //näde 1
            var cities = Tuple.Create("Tallinn", "Pariis", "Rooma", "London", "Helsingi");
            //tuple all on viis erinevat v"rust ja sellepärast saab antud
            //juhul 5 item-t sisetada
            Console.WriteLine("Euroopa linn: " + cities.Item5);
            Console.WriteLine("-----------------------------");

            //näide 2
            string[] city = { "Tallinn", "Pariis", "Rooma", "London", "Helsingi" };
            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine("Euroopa linnad:" + city[i]);
            }
            //for loopi abil kuvatakse kõik city muutuja all olevad
            //väärtused konsooli. Kui lisan [], siis see tähendab, et
            //muutuja on masiiv e array
            Console.WriteLine("-----------------------------");

            //näide 3
            Console.WriteLine("Euroopa linnad:" + city[4]);
            Console.WriteLine("-----------------------------");

            //näide 4
            Random number = new Random();
            int randomnumber = number.Next(0, 4);
            Console.WriteLine("Euroopa linn: " + city[randomnumber]);

        }
    }
}
