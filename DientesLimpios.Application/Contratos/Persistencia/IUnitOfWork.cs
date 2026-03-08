using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Application.Contratos.Persistencia
{
    public interface IUnitOfWork
    {
        Task Commit();

        Task Rollback();
    }
}
