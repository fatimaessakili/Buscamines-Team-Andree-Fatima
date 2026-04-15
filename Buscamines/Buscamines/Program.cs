using System.Text.RegularExpressions;

namespace Buscamines
{
    internal class Program
    {
        const int TEMPS_ANIMACIO = 200;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Tauler tauler = new Tauler(5,5,5);

            string input;
            int fila=0, columna=0;
            char opcio='?';

            Instruccions(); NetejarPantalla();

            do
            {
                Banner(); SaltDeLinia();
                Console.WriteLine(tauler); SaltDeLinia();

                Console.Write("> ");
                input = Console.ReadLine();

                // opció no vàlida
                opcio = '?';

                // lectura de la comanda
                if (CheckInput(input)) {
                    opcio = input[0];
                    fila = Convert.ToInt32(""+input[1]);
                    columna = Convert.ToInt32("" + input[2]);
                }

                // execució de la comanda
                switch (opcio)
                {
                    case 'F':
                    case 'f':
                        Animacio("Comanda marcar casella");
                        tauler.MarcaCasella(fila, columna);
                        break;
                    case 'D':
                    case 'd':
                        Animacio("Comanda destapar casella");
                        tauler.DescobrirCasella(fila, columna);
                        break;
                    default:
                        Animacio("Comanda no vàlida");
                        break;
                }

                NetejarPantalla();

            } while (!tauler.JocGuanyat && !tauler.JocPerdut);

            if(tauler.JocGuanyat)
                Console.WriteLine("HAS GUANYAT!!!");
            else
                Console.WriteLine("AVUI NO ERA EL TEU DIA...");
        }

        private static bool CheckInput(string input)
        {
            return Regex.IsMatch(input, @"^[FDfd][0-9][0-9]$");
        }
        private static void Instruccions()
        {
            Console.WriteLine("INSTRUCCIONS DEL BUSCAMINES");
            Console.WriteLine("***************************");
            SaltDeLinia();
            Console.WriteLine("Marcar/desmarcar una casella: ");
            Console.WriteLine("  - F00 => Marca/desmarca la casela [0,0]");
            Console.WriteLine("  - F34 => Marca/desmarca la casela [3,5]");
            SaltDeLinia();
            Console.WriteLine("Descobrir una casella: ");
            Console.WriteLine("  - D00 => Descobreix la casela [0,0]");
            Console.WriteLine("  - D34 => Descobreix la casela [3,5]");

            Console.WriteLine();
            Console.WriteLine("prem una tecla per continua");
            Console.ReadKey();
        }

        private static void Banner()
        {
            Console.WriteLine("**************");
            Console.WriteLine("* BUSCAMINES *");
            Console.WriteLine("**************");
        }

        private static void NetejarPantalla()
        {
            Console.Clear();
        }

        private static void SaltDeLinia()
        {
            Console.Write('\n');
        }

        private static void Animacio(string missatge)
        {
            Console.Write(missatge);
            Thread.Sleep(TEMPS_ANIMACIO);

            for(int i = 0; i < 3; i++)
            {
                Console.Write(".");
                Thread.Sleep(TEMPS_ANIMACIO);
            }

            Console.WriteLine();
        }

    }
}
