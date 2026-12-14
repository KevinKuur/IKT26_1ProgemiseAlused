namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            //kutsume meetodi nimega FileWordReader välja
            FileWordReader();
        }

        static void FileWordReader()
        {
            string line;
            int lineNumber = 1;

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    while (sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();
                        
                        Console.WriteLine($"{lineNumber}. {line} ({line.Length})");
                        
                        lineNumber++;

                        //tahan näha iga rea taga tähemarkide arvu
                        //tahan et iga rea ees oleks rea number

                        //mida peaks  tegema, et hakkaks kuvama faili sisu konsoolis?
                        Console.WriteLine(line);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
