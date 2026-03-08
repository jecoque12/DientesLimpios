using DientesLimpios.Application.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Application.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio
{
    public class ConsultaObtenerDetalleConsultorio:IRequest<ConsultorioDetalleDto>
    {
        public Guid Id { get; set; }
    }
}
