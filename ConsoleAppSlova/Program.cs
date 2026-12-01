string filename = @"C:\Users\sgomo\source\repos\ConsoleAppSlova\ConsoleAppSlova\TextFile1.txt";
string TxtObsah = File.ReadAllText(filename);
char[] oddelovac = { ' ', '\n', '\r', '\t' }; 
int pocetSlov = TxtObsah.Split(oddelovac, StringSplitOptions.RemoveEmptyEntries).Length;
Console.WriteLine("Počet slov v súbore je: " + pocetSlov);