using DientesLimpios.Application.Contratos.Persistencia;
using DientesLimpios.Application.Contratos.Repositorios;
using DientesLimpios.Persistencia.Repositorios;
using DientesLimpios.Persistencia.UnidadesDeTrabajo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Persistencia
{
    public static class RegistroDeServiciosDePersistencia
    {
        public static IServiceCollection RegistrarServicios(this IServiceCollection servicios)
        {
            servicios.AddDbContext<DientesLimpiosDbContext>(options =>
                options.UseSqlServer("name=DientesLimpiosConnectionString"));
            servicios.AddScoped<IRepositorioConsultorios, RepositorioConsultorios>();
            servicios.AddScoped<IUnitOfWork, UnidadTrabajoEFCore>();


            return servicios;
        }
    }
}
