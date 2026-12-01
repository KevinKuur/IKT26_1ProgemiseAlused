namespace AnimalLenght
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //1. masiivi tegemine
            string[] animalName = { "koer", "kass", "jänes", "sipelgasiil", "lendorav" };

            //2. programm peab aru saama sõna pikkusest
            int longername = animalName[0].Length;
            string longerNameString = animalName[0];

            //3. for loopi tuleb teha, et saaks nimede pikkust omavahel võrrelda
            //for loopi sees tuleks kasutada if-1
            for (int i = 0; i <animalName.Length; i++)
            {
                //tuleb kasutada if-1
                //ja selle sees vaadatakse, kas longername on väiksem võrreldes
                //uue nimega, mida hakatakse võrdlema
                if (longername < animalName[i].Length)
                {
                    longername = animalName[i].Length;
                    longerNameString = animalName[i];
                }

                int animalLenght = AnimalLenght(animalName[i]);
                Console.WriteLine(animalName[i] + " = ");
                Console.WriteLine(animalName);
                Console.WriteLine();
            }

            Console.WriteLine("Pikim nimi oli {0} ja mitte nime pikkus oli: {1}", longerNameString, longername);
        }
        //meetod
        static int AnimalLenght(string animalName)
        {
            return animalName.Length;
        }
    }
}
