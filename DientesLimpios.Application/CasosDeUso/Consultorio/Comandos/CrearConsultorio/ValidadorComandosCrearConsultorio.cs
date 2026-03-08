using DientesLimpios.Application.CasosDeUso.Consultorios.Comandos.CrearConsultorio;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Application.CasosDeUso.Consultorio.Comandos.CrearConsultorio
{
    public class ValidadorComandosCrearConsultorio: AbstractValidator<CrearConsultorioCommand>
    {
        public ValidadorComandosCrearConsultorio()
        {
            RuleFor(p => p.Nombre)
                .NotEmpty().WithMessage("El campo {PropertyName} es requerido");
        }
    }
}
