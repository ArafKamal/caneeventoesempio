using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _05102026_07102026
{
    internal class Cane : Animale
    {

        // variabili costanti (per gli eventi, esempio)
        public const int EnergiaIniziale = 100;
        public const int EnergiaPersaPerVerso = 10;
        public const int SogliaMoribondo = 20;

        private int _energia;

        public Cane(string nome, int age) : base(nome, age)
        {
            _energia = EnergiaIniziale;
        }

        public int Energia
        {
            get { return _energia; }
        }

        public bool StaMorendo
        {
            get { return _energia < SogliaMoribondo; }
        }



        // EVENTO1: scatta ogni volta che l'energia cambia
        public event EventHandler<EnergiaEventArgs>? EnergiaCambiata;

        // EVENTO2: scatta una sola volta, quando il cane scende sotto la soglia
        public event EventHandler? IniziaAMorire;




        public override string Verso()
        {
            PerdiEnergia(EnergiaPersaPerVerso); // perdita energia, guaradre la funziona in basso
            return "Bau";
        }



        // funziona per la perdita di energia
        public void PerdiEnergia(int quantita)
        {
            var precedente = _energia;

            // L'energia non scende mai sotto zero
            _energia = Math.Max(0, _energia - quantita);

            // Invoke chiama tutti i metodi iscritti all'evento
            EnergiaCambiata?.Invoke(this, new EnergiaEventArgs(precedente, _energia));

            // Scatta solo quando si attraversa la soglia (da >= 20 a < 20)
            if (precedente >= SogliaMoribondo && _energia < SogliaMoribondo)
            {
                IniziaAMorire?.Invoke(this, EventArgs.Empty);
            }
        }


        
    }




    // EVENTO (FUORI DALLA CLASSE)       /////////// se si vuole fare una classe separata, si può fare anche file separato,
                                         ///////////// non si sminchia e non bisgona di reeredetia etc
    internal sealed class EnergiaEventArgs : EventArgs
    {
        public EnergiaEventArgs(int precedente, int attuale)
        {
            Precedente = precedente;
            Attuale = attuale;
        }

        public int Precedente { get; }

        public int Attuale { get; }

        public int Differenza
        {
            get { return Attuale - Precedente; }
        }
    }
}
