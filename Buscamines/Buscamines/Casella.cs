using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Buscamines
{
    public class Casella
    {
        const char BUIDA = '.';
        const char OCULTA = '#';
        const char DESCOBERTA = ' ';
        const char MARCADA = 'F';
        const char MINA = 'X';

        public bool EsMina { get; set; } = false;
        public bool TeBandera { get; set; } = false;
        public bool Descoberta { get; set; } = false;
        public int MinesAdjacents { get; set; } = 0;

        public Casella() { }

        /// <summary>
        /// Retorna l'estat de la casella.
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return base.ToString();
        }
    }
}
