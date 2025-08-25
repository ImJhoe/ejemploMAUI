using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppProductos.Models
{
    public class Compra
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public string TipoFactura { get; set; } = string.Empty;
        public decimal Descuento { get; set; }
        public DateTime Fecha { get; set; }
    }
}
