using System;
using System.Collections.Generic;
using System.Text;

namespace GiocoDell_Oca
{
    public class Casella
    {
        public int Numero { get; }
        public string Azione { get; set; }

        public event EventHandler? Oca;
        public event EventHandler? Casa;
        public event EventHandler? Prigione;
        public event EventHandler? Labirinto;
        public event EventHandler? Scheletro;

        public Casella(int num, string azione)
        {
            Numero = num;
            Azione = azione;
        }

        public void Attiva()
        {
            switch (Azione)
            {
                case "Oca":
                case "Ponte":
                    Oca?.Invoke(this, EventArgs.Empty);
                    break;
                case "Casa":
                    Casa?.Invoke(this, EventArgs.Empty);
                    break;
                case "Prigione":
                    Prigione?.Invoke(this, EventArgs.Empty);
                    break;
                case "Labirinto":
                    Labirinto?.Invoke(this, EventArgs.Empty);
                    break;
                case "Scheletro":
                    Scheletro?.Invoke(this, EventArgs.Empty);
                    break;
            }
        }
    }
}
