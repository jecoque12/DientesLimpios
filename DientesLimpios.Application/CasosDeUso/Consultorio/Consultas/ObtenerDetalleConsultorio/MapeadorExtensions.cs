using DientesLimpios.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Application.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio
{
    public static class MapeadorExtensions
    {
        public static ConsultorioDetalleDto MapearToDto(this Domain.Entities.Consultorio consultorio)
        {
            return new ConsultorioDetalleDto
            {
                Id = consultorio.Id,
                Nombre = consultorio.Nombre
            };
        }
    }
}
