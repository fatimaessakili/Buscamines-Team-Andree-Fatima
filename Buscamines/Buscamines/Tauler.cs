using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buscamines
{
    public class Tauler
    {
        public int Files { get; }
        public int Columnes { get; }

        public Casella[][] mapa;

        /// <summary>
        /// Retorna cert si totes les caselles han estat descobertes
        /// </summary>
        // Fatima - win condition
        public bool JocGuanyat
        {
            get
            {
                for (int i = 0; i < Files; i++)
                {
                    for (int j = 0; j < Columnes; j++)
                    {
                        if (!mapa[i][j].EsMina && !mapa[i][j].Descoberta)
                            return false;
                    }
                }
                return true;
            }
        }

        /// <summary>
        /// Retorna cert alguna caseDlla amb Mina ha estat descoberta
        /// </summary>
        // Fatima - lose condition
        public bool JocPerdut
        {
            get
            {
                for (int i = 0; i < Files; i++)
                {
                    for (int j = 0; j < Columnes; j++)
                    {
                        if (mapa[i][j].EsMina && mapa[i][j].Descoberta)
                            return true;
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// Crear el mapa i afegir les mines
        /// </summary>
        /// <param name="files"></param>
        /// <param name="columnes"></param>
        public Tauler(int files, int columnes, int numMines)
        {
            if(files>9 || columnes>9)
                throw new Exception("LES FILES I LES COLUMNES NO HAN DE SER MAJORS A 9");

            if (numMines > files * columnes)
                throw new Exception("HI HA MASSES MINES EN AQUEST TAULER");

            Files = files;
            Columnes = columnes;    

            GenerarElMapa();
            AfegirLesMines(numMines);
            AssignarMinesVeines();
        }

        /// <summary>
        /// Crea el mapa i afegeix les caselles a cada posició
        /// </summary>
        // Fatima - generar mapa
        private void GenerarElMapa()
        {
            mapa = new Casella[Files][];

            for (int i = 0; i < Files; i++)
            {
                mapa[i] = new Casella[Columnes];

                for (int j = 0; j < Columnes; j++)
                {
                    mapa[i][j] = new Casella();
                }
            }
        }

        /// <summary>
        /// Afegeix les mines de manera aleatòria
        /// </summary>
        /// <param name="numMines"></param>
        // Fatima - add mines
        private void AfegirLesMines(int numMines)
        {
            Random rnd = new Random();
            int count = 0;

            while (count < numMines)
            {
                int f = rnd.Next(Files);
                int c = rnd.Next(Columnes);

                if (!mapa[f][c].EsMina)
                {
                    mapa[f][c].EsMina = true;
                    count++;
                }
            }
        }


        /// <summary>
        /// retorna una string que conté el tauler del joc
        /// </summary>
        /// <returns></returns>
        // Fatima - display board
        public override string ToString()
        {
            string s = "";

            for (int i = 0; i < Files; i++)
            {
                for (int j = 0; j < Columnes; j++)
                {
                    Casella c = mapa[i][j];

                    if (c.TeBandera)
                        s += "F ";
                    else if (!c.Descoberta)
                        s += "# ";
                    else if (c.EsMina)
                        s += "X ";
                    else
                        s += c.MinesAdjacents + " ";
                }
                s += "\n";
            }

            return s;
        }
        /// <summary>
        /// Marca o desmarca una casella.
        /// Si les posicions no són correctes, no fa res.
        /// </summary>
        /// <param name="fila"></param>
        /// <param name="columna"></param>
        // Fatima - mark cell
        public void MarcaCasella(int fila, int columna)
        {
            if (fila < 0 || columna < 0 || fila >= Files || columna >= Columnes)
                return;

            mapa[fila][columna].TeBandera = !mapa[fila][columna].TeBandera;
        }

        /// <summary>
        /// Descobreix una casella i les caselles que té al voltant.
        /// Per descobrir les caselles que tens al voltant utilitza
        /// la funció <b>DescobrirMinesAlVoltant</b>.
        /// </summary>
        /// <param name="fila"></param>
        /// <param name="columna"></param>
        // Fatima - reveal cell
        public void DescobrirCasella(int fila, int columna)
        {
            if (fila < 0 || columna < 0 || fila >= Files || columna >= Columnes)
                return;

            if (mapa[fila][columna].Descoberta || mapa[fila][columna].TeBandera)
                return;

            mapa[fila][columna].Descoberta = true;

            if (!mapa[fila][columna].EsMina && mapa[fila][columna].MinesAdjacents == 0)
            {
                DescobrirMinesAlVoltant(fila, columna);
            }
        }

        /// <summary>
        /// Calcula per una posició, el nombre de bombes veines que hi ha.
        /// Si la posició no és vàlida, retorna un 0.
        /// </summary>
        /// <param name="fila"></param>
        /// <param name="columna"></param>
        // Fatima - count adjacent mines
        private int ContaMinesAlVoltant(int fila, int columna)
        {
            int count = 0;

            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    int nf = fila + i;
                    int nc = columna + j;

                    if (nf >= 0 && nc >= 0 && nf < Files && nc < Columnes)
                    {
                        if (mapa[nf][nc].EsMina)
                            count++;
                    }
                }
            }

            return count;
        }

        /// <summary>
        /// Assigna a cada casella del tauler, el nombre de mines veines que té.
        /// </summary>
        // Fatima - assign adjacent mines
        private void AssignarMinesVeines()
        {
            for (int i = 0; i < Files; i++)
            {
                for (int j = 0; j < Columnes; j++)
                {
                    mapa[i][j].MinesAdjacents = ContaMinesAlVoltant(i, j);
                }
            }
        }

        /// <summary>
        /// Descobrir les caselles que són buides, 
        /// al costat de la casella (fila, columna)
        /// </summary>
        private void DescobrirMinesAlVoltant(int fila, int columna)
        {
            try
            {
                if(!mapa[fila][columna].Descoberta && !mapa[fila][columna].EsMina)
                {
                    mapa[fila][columna].Descoberta = true;

                    for (int i = -1; i <= 1; i++)
                        for (int j = -1; j <= 1; j++)
                            if (!(i == 0 && j == 0))
                                   DescobrirMinesAlVoltant(fila + i, columna + j);
                }

            } catch (Exception e) { }

        }

    }
}
