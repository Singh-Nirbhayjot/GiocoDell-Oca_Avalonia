using System;
using System.Collections.Generic;
using System.Text;

namespace GiocoDell_Oca
{
    public class Tabellone
    {
        public List<Casella> Caselle { get; }
        public int[] Posizione { get; }      
        public int[] TurniFermi { get; }
        public bool[] InPrigione { get; }
        public bool TurnoG1 { get; private set; } 

        private Random dado = new Random();
        public int UltimoLancio { get; private set; }
        public int Dado1 { get; private set; }
        public int Dado2 { get; private set; }
        public bool Finito { get; private set; }
        public event EventHandler<string>? Messaggio;
        public event EventHandler<string>? Fine;
        public event EventHandler? TabelloneAggiornato;

        public Tabellone()
        {
            Caselle = new List<Casella>();
            Posizione = new int[3];
            TurniFermi = new int[3];
            InPrigione = new bool[3];
            InizializzaPartita();
        }

        public void InizializzaPartita()
        {
            Caselle.Clear();
            Posizione[1] = 0;
            Posizione[2] = 0;
            TurniFermi[1] = 0;
            TurniFermi[2] = 0;
            InPrigione[1] = false;
            InPrigione[2] = false;
            TurnoG1 = true;
            Finito = false;
            UltimoLancio = 0;
            Dado1 = 0;
            Dado2 = 0;

            for (int i = 1; i <= 63; i++)
            {
                string azione = "Normale";
                if (i == 5 || i == 9 || i == 18 || i == 27 || i == 36 || i == 45 || i == 54) azione = "Oca";
                else if (i == 6) azione = "Ponte";
                else if (i == 19) azione = "Casa";
                else if (i == 31) azione = "Prigione";
                else if (i == 42) azione = "Labirinto";
                else if (i == 58) azione = "Scheletro";

                Casella c = new Casella(i, azione);
                
                if (azione == "Oca" || azione == "Ponte") c.Oca += GestisciOca;
                else if (azione == "Casa") c.Casa += GestisciCasa;
                else if (azione == "Prigione") c.Prigione += GestisciPrigione;
                else if (azione == "Labirinto") c.Labirinto += GestisciLabirinto;
                else if (azione == "Scheletro") c.Scheletro += GestisciScheletro;

                Caselle.Add(c);
            }
            TabelloneAggiornato?.Invoke(this, EventArgs.Empty);
        }

        public int GiocatoreCorrente() => TurnoG1 ? 1 : 2;
        public int Avversario() => TurnoG1 ? 2 : 1;

        public void Lancio()
        {
            if (Finito) return;

            int g = GiocatoreCorrente();
            int a = Avversario();

            if (TurniFermi[g] > 0)
            {
                TurniFermi[g]--;
                Messaggio?.Invoke(this, $"Giocatore {g} è nella CASA e salta il turno (stop rimasti: {TurniFermi[g]}).");
                CambiaTurno();
                return;
            }
            if (InPrigione[g])
            {
                Messaggio?.Invoke(this, $"Giocatore {g} è in PRIGIONE e salta il turno.");
                CambiaTurno();
                return;
            }

            Dado1 = dado.Next(1, 7);
            Dado2 = dado.Next(1, 7);
            UltimoLancio = Dado1 + Dado2;

            int partenza = Posizione[g];
            Messaggio?.Invoke(this, $"Giocatore {g} ha tirato {Dado1} + {Dado2} = {UltimoLancio}");

            Spostati(UltimoLancio);

            int posFinale = Posizione[g];
            if (posFinale > 0 && posFinale != 31 && posFinale != 63 && posFinale == Posizione[a])
            {
                Messaggio?.Invoke(this, $"Collisione! G{g} manda indietro G{a} alla casella {partenza}!");
                Posizione[a] = partenza;
            }

            Messaggio?.Invoke(this, $"Giocatore {g} si trova ora sulla casella {Posizione[g]}");

            ControllaVittoria();
            CambiaTurno();
        }

        private void Spostati(int passi)
        {
            int g = GiocatoreCorrente();
            int nuova = Posizione[g] + passi;

            if (nuova > 63)
            {
                int eccesso = nuova - 63;
                nuova = 63 - eccesso;
                Messaggio?.Invoke(this, $"Superata la 63! Rimbalzo indietro di {eccesso} caselle (vai alla {nuova}).");
            }

            Posizione[g] = nuova;
            TabelloneAggiornato?.Invoke(this, EventArgs.Empty);

            if (nuova > 0 && nuova <= 63)
            {
                Caselle[nuova - 1].Attiva();
            }
        }

        private void CambiaTurno()
        {
            if (!Finito)
            {
                TurnoG1 = !TurnoG1;
                TabelloneAggiornato?.Invoke(this, EventArgs.Empty);
            }
        }

        private void ControllaVittoria()
        {
            if (Posizione[1] == 63)
            {
                Finito = true;
                Fine?.Invoke(this, "HA VINTO IL GIOCATORE n°1");
            }
            else if (Posizione[2] == 63)
            {
                Finito = true;
                Fine?.Invoke(this, "HA VINTO IL GIOCATORE n°2");
            }
        }
        private void GestisciOca(object? sender, EventArgs e)
        {
            Casella? c = sender as Casella;
            Messaggio?.Invoke(this, $"Casella {c?.Azione} ({c?.Numero})! Avanza di altri {UltimoLancio} passi.");
            Spostati(UltimoLancio);
        }

        private void GestisciCasa(object? sender, EventArgs e)
        {
            int g = GiocatoreCorrente();
            TurniFermi[g] = 3;
            Messaggio?.Invoke(this, $"Casella CASA! G{g} rimarrà fermo per 3 turni.");
        }

        private void GestisciPrigione(object? sender, EventArgs e)
        {
            int g = GiocatoreCorrente();
            int a = Avversario();

            if (InPrigione[a] && Posizione[a] == 31)
            {
                InPrigione[a] = false;
                Messaggio?.Invoke(this, $"PRIGIONE: G{g} libera G{a} ed entra al suo posto!");
            }
            else
            {
                Messaggio?.Invoke(this, $"PRIGIONE: G{g} è rinchiuso finché l'altro non arriva.");
            }
            InPrigione[g] = true;
        }

        private void GestisciLabirinto(object? sender, EventArgs e)
        {
            Messaggio?.Invoke(this, "LABIRINTO: Ti sei perso! Torni alla casella 39.");
            Posizione[GiocatoreCorrente()] = 39;
            TabelloneAggiornato?.Invoke(this, EventArgs.Empty);
        }

        private void GestisciScheletro(object? sender, EventArgs e)
        {
            Messaggio?.Invoke(this, "SCHELETRO: Disastro! Torni alla casella 1.");
            Posizione[GiocatoreCorrente()] = 1;
            TabelloneAggiornato?.Invoke(this, EventArgs.Empty);
        }
    }
}
