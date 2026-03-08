using DientesLimpios.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Domain.Entities
{
    public class Consultorio
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; } = null!;


        public Consultorio(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
            {
                throw new ExcepcionReglaDeNegocio($"el {nameof(Nombre)} es obligatorio");
            }
            Nombre = nombre;
            Id = Guid.CreateVersion7();

        }
    }
}
