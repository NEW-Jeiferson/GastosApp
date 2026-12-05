using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace GastosApp.Validaciones
{
    public static class Validaciones
    {
        //contrutor
        public static string? Validar(string? descripcion, string? montoTexto,
                                 string? categoria, DateTime fecha, out decimal monto)
        {

            monto = 0m;

            if (string.IsNullOrWhiteSpace(descripcion))
                return "La descripcion es obligatoria";

            if (string.IsNullOrWhiteSpace(categoria)) return "Selecciona una categoria";

            if (monto <= 0) return "el monto debe ser mayor a cero";

            if (fecha.Date > DateTime.Today) return "la fecha no puede ser futura";

            if (!decimal.TryParse(montoTexto, NumberStyles.Number, CultureInfo.CurrentCulture, out monto))
                return "El monto debe ser un número válido.";
            return null;
        
        }



    }
    
}
