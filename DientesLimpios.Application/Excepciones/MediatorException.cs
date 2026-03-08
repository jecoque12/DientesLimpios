using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Application.Excepciones
{
    public class MediatorException : Exception
    {
        public MediatorException(string message) : base(message)
        {
        }
      
    }
}
