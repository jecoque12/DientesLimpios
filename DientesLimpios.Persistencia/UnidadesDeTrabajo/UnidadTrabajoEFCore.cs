using DientesLimpios.Application.Contratos.Persistencia;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Persistencia.UnidadesDeTrabajo
{
    public class UnidadTrabajoEFCore : IUnitOfWork
    {
        private readonly DientesLimpiosDbContext context;

        public UnidadTrabajoEFCore(DientesLimpiosDbContext context)
        {
            this.context = context;
        }
        public async Task Commit()
        {
            await context.SaveChangesAsync();
        }

        public async Task Rollback()
        {
            return Task.CompletedTask;
        }
    }
}
