using DientesLimpios.Application.CasosDeUso.Consultorio.Comandos.CrearConsultorio;
using DientesLimpios.Application.Contratos.Persistencia;
using DientesLimpios.Application.Contratos.Repositorios;
using DientesLimpios.Application.Excepciones;
using DientesLimpios.Application.Utilidades.Mediador;
using DientesLimpios.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Application.CasosDeUso.Consultorios.Comandos.CrearConsultorio
{
    public class CasoDeUsoCrearConsultorio: IRequestHandler<CrearConsultorioCommand, Guid>
    {
        private readonly IRepositorioConsultorios repositorio;
        private readonly IUnitOfWork unitOfWork;
        public CasoDeUsoCrearConsultorio(IRepositorioConsultorios repositorio, IUnitOfWork unitOfWork)
        {
            this.repositorio = repositorio;
            this.unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CrearConsultorioCommand command)
        {



            var consultorio = new Domain.Entities.Consultorio(command.Nombre);


            try
            {

                var respuesta = await repositorio.Agregar(consultorio);

                await unitOfWork.Commit();

                return respuesta.Id;
            }
            catch (Exception)
            {
                await unitOfWork.Rollback();
                throw;
            }
        }
    }
}
