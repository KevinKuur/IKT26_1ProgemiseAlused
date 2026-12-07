namespace DictionaryForeach
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //var on muutuja
            //miks on see vajalik
            //kus toimub andmete osting, siis tavalises nimekirjas on
            //tuleb kogu nimekiri läbi otsida, aga Dictionary puhul
            //ostsib esimeses key väärtuse abil ülesse ja on kiirem
            var domains = new Dictionary<string, string>()
            {
                {"fi", "Finland" },
                {"se", "Sweden" },
                {"de", "Germany" },
                {"fr", "France" },
                {"es", "Spain" },
            };

            //kasutame foreachi
            int i = 0;
            foreach (var domain in domains)
            {
                i++;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {i}");
            }

            int j = 0;
            //negatiivset numbrite poole loendus toimub
            foreach (var domain in domains)
            {
                j--;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {j}");
            }
        }
    }
}
