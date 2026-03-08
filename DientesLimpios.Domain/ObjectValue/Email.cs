using DientesLimpios.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Domain.ObjectValue
{
    public record Email
    {
        public string Value { get; } = null!;
        public Email(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new ExcepcionReglaDeNegocio($"El {nameof(email)} es obligatorio");
            }
            if (!email.Contains("@"))
            {
                throw new ExcepcionReglaDeNegocio($"El {nameof(email)} no es válido");
            }

            Value = email;

        }
    }
}
