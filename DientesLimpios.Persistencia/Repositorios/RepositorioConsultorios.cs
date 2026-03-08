using DientesLimpios.Application.Contratos.Repositorios;
using DientesLimpios.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Persistencia.Repositorios
{
    public class RepositorioConsultorios : Repositorio<Consultorio>,IRepositorioConsultorios
    {
        public RepositorioConsultorios(DientesLimpiosDbContext context):base(context)
        {
            
        }
        public Task Actualizar(Consultorio entidad)
        {
            throw new NotImplementedException();
        }

        public Task<Consultorio> Agregar(Consultorio entidad)
        {
            throw new NotImplementedException();
        }

        public Task Borrar(Consultorio entidad)
        {
            throw new NotImplementedException();
        }

        public Task<Consultorio?> ObtenerPorId(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Consultorio>> ObtenerTodos()
        {
            throw new NotImplementedException();
        }
    }
}
