using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Application.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio
{
    public class ConsultorioDetalleDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }
}
