using DientesLimpios.Application.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio;
using DientesLimpios.Application.CasosDeUso.Consultorios.Comandos.CrearConsultorio;
using DientesLimpios.Application.Utilidades.Mediador;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Application
{
    public static class DependecyInjection
    {
        public static IServiceCollection AgregarServiciosDeAplicacion(this IServiceCollection servicios)
        {

            servicios.AddTransient<IMediator, SimpleMediator>();
            servicios.AddScoped<IRequestHandler<CrearConsultorioCommand, Guid>, CasoDeUsoCrearConsultorio>();
            servicios.AddScoped<IRequestHandler<
                ConsultaObtenerDetalleConsultorio
                , ConsultorioDetalleDto>
                , CasoDeUsoObtenerDetalleConsultorio>();
            return servicios;
        }
    }
}
