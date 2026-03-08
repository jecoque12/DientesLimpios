using DientesLimpios.Application.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Application.CasosDeUso.Consultorios.Comandos.CrearConsultorio
{
    public class CrearConsultorioCommand:IRequest<Guid>
    {
        public required string Nombre { get; set; }
    }
}
