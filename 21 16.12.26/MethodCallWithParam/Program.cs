namespace MethodCallWithParam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //Intro meetod tuleb esile kutsuda
            Program pro = new();
            

            Console.WriteLine(pro.Intro("Mari", 18));
            Console.WriteLine(pro.Intro("Mart", 15));
            Console.WriteLine(pro.Intro("Märt", 63));
        }
        //tuleb kirjutada meetod nimega Intro, milles on name ja age muutujad
        public string Intro(string name, int age)
        {
            return $"Tere, minu nimi on {name} ja ma olen {age}-aastane.";
        } 
    }
}