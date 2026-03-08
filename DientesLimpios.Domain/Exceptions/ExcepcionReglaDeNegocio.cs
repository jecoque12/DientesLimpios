using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace DientesLimpios.Domain.Exceptions
{
    public class ExcepcionReglaDeNegocio : Exception
    {
        public ExcepcionReglaDeNegocio(string message)
            :base(message)
        {
                
        }
    }
}
