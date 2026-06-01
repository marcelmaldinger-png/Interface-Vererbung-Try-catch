using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface___Vererbung__Try_catch
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Konto Kunde = new Konto();
            {
                Kunde.DruckeAuszug();
                Kunde.Einzahlung(250);
                Kunde.DruckeAuszug();
                try
                {
                    Kunde.Abheben(500);
                    Kunde.Abheben(4000);
                }
                catch (Exception ex)
                {
                    
                    Console.WriteLine("Achtung: " + ex.Message);
                }




            }
            Sparkonto sparkonto = new Sparkonto();
            {
                sparkonto.Einzahlung(521);
                sparkonto.DruckeAuszug();
                sparkonto.ZinsenBerechnen();

            }


        }
    }
}
