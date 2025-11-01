using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadParcial2ASCC.Entities
{
    public class Programa
    {
        public int Id { get; set; }
        public int IdCanal { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public int Duracion { get; set; }
        public string Productor { get; set; }
        public DateTime FechaEstreno { get; set; }
        public int Estado { get; set; } 
        // Relación con Canal
        public Canal Canal { get; set; }
    }
}
