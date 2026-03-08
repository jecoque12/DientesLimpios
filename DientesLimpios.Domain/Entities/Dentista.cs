using DientesLimpios.Domain.Exceptions;
using DientesLimpios.Domain.ObjectValue;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Domain.Entities
{
    public class Dentista
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; } = null!;
        public Email Email { get; private set; } = null!;
        public Dentista(string nombre, Email email)
        {
            if(string.IsNullOrEmpty(nombre))
            {
                throw new ExcepcionReglaDeNegocio($"El {nameof(nombre)} es obligatorio");
            }
            if(email == null)
            {
                throw new ExcepcionReglaDeNegocio($"El {nameof(email)} es obligatorio");
            }
            Id = Guid.CreateVersion7();
            Nombre = nombre;
            Email = email;
        }
    }

}
