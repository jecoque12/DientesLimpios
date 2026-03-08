using DientesLimpios.Application.Contratos.Repositorios;
using DientesLimpios.Application.Excepciones;
using DientesLimpios.Application.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Application.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio
{
    public class CasoDeUsoObtenerDetalleConsultorio : IRequestHandler<ConsultaObtenerDetalleConsultorio, ConsultorioDetalleDto>
    {
        private readonly IRepositorioConsultorios repositorioConsultorios;

        public CasoDeUsoObtenerDetalleConsultorio(IRepositorioConsultorios repositorioConsultorios)
        {
            this.repositorioConsultorios = repositorioConsultorios;
        }

        public async Task<ConsultorioDetalleDto> Handle(ConsultaObtenerDetalleConsultorio request)
        {
            var consultorio = await repositorioConsultorios.ObtenerPorId(request.Id);

            if(consultorio is null)
            {
                throw new NotFoundException();

            }
           


            return consultorio.MapearToDto(); 
        }
    }
}
