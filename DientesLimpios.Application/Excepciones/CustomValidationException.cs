using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Application.Excepciones
{
    public class CustomValidationException:Exception
    {
        public List<string> ErroresDeValidación { get; set; } = [];

        public CustomValidationException(ValidationResult validationResult)
        {
            foreach(var error in validationResult.Errors)
            {
                ErroresDeValidación.Add(error.ErrorMessage);
            }
        }

    }
}
