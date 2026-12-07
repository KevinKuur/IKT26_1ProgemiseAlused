using System.ComponentModel.Design;
using System.Threading.Channels;

namespace DictionaryCountrycode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            var countries = new Dictionary<string, string>()
            {
                {"fi", "Finland" },
                {"se", "Sweden" },
                {"de", "Germany" },
                {"fr", "France" },
                {"es", "Spain" },
            };
            //Küsi kasutajalt riigikoodi.
            //Kui kood on sõnastikus, kuva vastava riigi nimi 
            Console.WriteLine("sisesta riigikood");
            string code = Console.ReadLine();

            
            if (countries.ContainsKey(code))
            {
                Console.WriteLine("riik on:" + countries[code]);
            }
            else
            {
                Console.WriteLine("Sellist riiki ei ole");
            }
            Console.WriteLine("--------------------------------");
            foreach (var country in countries)
            {
                if (country.Key == code)
                {
                    Console.WriteLine("riik on:" + country.Value);
                }
            }
        }
    }
}
