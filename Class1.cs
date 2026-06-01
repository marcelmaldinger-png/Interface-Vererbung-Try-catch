using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Interface___Vererbung__Try_catch
{

    interface IBankAktion
    {
        void DruckeAuszug();

    }



    class Konto : IBankAktion
    {
        protected decimal kontostand = 1000M;

        public void DruckeAuszug()
        {
            Console.WriteLine($"Akutelles Guthaben: {kontostand} Euro");
        }






        public void Einzahlung(decimal einzahlung)
        {

            kontostand += einzahlung;

            Console.WriteLine($"Du hast {einzahlung} Euro eingezahlt");



        }

        public void Abheben(decimal betrag)
        {
            if (betrag > kontostand)
            {
                
                throw new Exception("Fehler: Du hast nicht genug Geld auf dem Konto!");
            }

            kontostand -= betrag;
            Console.WriteLine($"Du hast {betrag} Euro abgehoben.");
        }
    }

    class Sparkonto : Konto
    {
        public void ZinsenBerechnen()
        {
            kontostand += (kontostand * 0.02M);
        }
    }

}