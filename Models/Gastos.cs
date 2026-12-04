using SQLite;

namespace GastosApp
{
    [Table("Gastos")]
    public class Gastos
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Descripcion { get; set; } = String.Empty;

        [NotNull]
        public decimal Monto { get; set; }

        [NotNull]
        public string Categoria { get; set; } = String.Empty;

        [NotNull]
        public DateTime Fecha { get; set; } = DateTime.Today;



        [Ignore]
        public string PrecioFormateado => Monto.ToString("C");


        public Gastos() { }

        public Gastos(int id, string descripcion, decimal monto, string categoria, DateTime fecha)
        {
            Id = id;
            Descripcion = descripcion;
            Monto = monto;
            Categoria = categoria;
            Fecha = fecha;
        }
    }


   
}


