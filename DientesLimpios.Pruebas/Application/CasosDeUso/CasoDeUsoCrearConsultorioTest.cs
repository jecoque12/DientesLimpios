using DientesLimpios.Application.CasosDeUso.Consultorio.Comandos.CrearConsultorio;
using DientesLimpios.Application.CasosDeUso.Consultorios.Comandos.CrearConsultorio;
using DientesLimpios.Application.Contratos.Persistencia;
using DientesLimpios.Application.Contratos.Repositorios;
using DientesLimpios.Application.Excepciones;
using DientesLimpios.Domain.Entities;
using FluentValidation;
using FluentValidation.Results;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Pruebas.Application.CasosDeUso
{
    [TestClass]
    public class CasoDeUsoCrearConsultorioTest
    {
        private IRepositorioConsultorios repositorio;
        private IUnitOfWork unitOfWork;
        private CasoDeUsoCrearConsultorio casoDeUsoCrearConsultorio;

        [TestInitialize]
        public void Setup()
        {
            repositorio = Substitute.For<IRepositorioConsultorios>();
            unitOfWork = Substitute.For<IUnitOfWork>();
            casoDeUsoCrearConsultorio = new CasoDeUsoCrearConsultorio(repositorio, unitOfWork);
        }
        [TestMethod]
        public async Task Handle_ValidCommand_GetIdConsultorio()
        {
            var commad = new CrearConsultorioCommand { Nombre = "Consultorio 1" };


            var consultorioCreado = new Consultorio("Consultorio 1");

            repositorio.Agregar(Arg.Any<Consultorio>()).Returns(consultorioCreado);

            var resultado = await casoDeUsoCrearConsultorio.Handle(commad);

            await repositorio.Received(1).Agregar(Arg.Any<Consultorio>());
            await unitOfWork.Received(1).Commit();
            Assert.AreNotEqual(Guid.Empty, resultado);


        }
     
        [TestMethod]
        public async Task Handle_ExistError_RollBack()
        {
            var commad = new CrearConsultorioCommand { Nombre = "Consultorio" };

            repositorio.Agregar(Arg.Any<Consultorio>()).Throws<Exception>();


            await Assert.ThrowsExactlyAsync<Exception>(async () =>
            {
                var resultado = await casoDeUsoCrearConsultorio.Handle(commad);
            });

            await unitOfWork.Received(1).Rollback();

        }
    }
}
