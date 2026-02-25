namespace Verifica
{
    internal class Program
    {
        static bool verifica(string parola)
        {
            parola = parola.ToUpper();
            char[] lettere = parola.ToCharArray();
            bool verifica = true;
  
            for(int i = 0; i < lettere.Length; i++)
            {
                for(int j = i + 1; j < lettere.Length; j++)
                {
                    if(lettere[i] == lettere[j])
                    {
                        verifica = false;
                    }
                }
            }
            return verifica;
        }
        static void genera(string parola)
        {
            parola = parola.Replace(" ", "");
            char[] arrayP = parola.ToCharArray();
            string r = "" + arrayP[0];
            Console.Write(r);

            for(int i = 1; i < arrayP.Length; i++)
            {
                bool d = false;

                for(int j = i - 1; j > 0; j--)
                {
                    if (arrayP[i] == arrayP[j] || arrayP[i] == 'C')
                    {
                        d = true;
                    }
                }

                if(d == false)
                {
                    Console.Write(arrayP[i]);
                }
            }
        }
        static void Main(string[] args)
        {
            string parola = "vangogh";
            string PAROLA = "CIO CHE E FATTO CON AMORE E BEN FATTO";
            
            
            if (verifica(parola) == false)
            {
                Console.Write("false");
            }
            else
            {
                Console.Write("true");
            }

            Console.WriteLine();

            genera(PAROLA);
        }
    }
}
