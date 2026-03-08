using DientesLimpios.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Domain.ObjectValue
{
    public record IntervaloTiempo
    {
        public DateTime Inicio { get; }
        public DateTime Fin { get; }

        public IntervaloTiempo(DateTime inicio, DateTime fin)
        {
            if (inicio >= fin)
            {
                throw new ExcepcionReglaDeNegocio("La fecha de inicio debe ser menor a la fecha de fin");
            }
           

            Inicio = inicio;
            Fin = fin;
        }
    }
}
