using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.Entidades
{
    public class Talla
    {
        private int idTalla;
        private int talla;
        private string tallazapato;
        private string cantidad;

        public int IdTalla { get => idTalla; set => idTalla = value; }
        //public int talla { get => talla; set => talla = value; }
        public string Tallazapato { get => tallazapato; set => tallazapato = value; }
        public string Cantidad { get => cantidad; set => cantidad = value; }
    }
}
