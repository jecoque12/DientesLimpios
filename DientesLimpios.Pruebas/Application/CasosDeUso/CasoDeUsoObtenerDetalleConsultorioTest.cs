using DientesLimpios.Application.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio;
using DientesLimpios.Application.Contratos.Repositorios;
using DientesLimpios.Application.Excepciones;
using DientesLimpios.Domain.Entities;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Pruebas.Application.CasosDeUso
{
    [TestClass]
    public class CasoDeUsoObtenerDetalleConsultorioTest
    {
#pragma warning disable CS8618 // Un campo que no acepta valores NULL debe contener un valor distinto de NULL al salir del constructor. Considere la posibilidad de agregar el modificador "required" o declararlo como un valor que acepta valores NULL.
        private  IRepositorioConsultorios repositorio;
#pragma warning restore CS8618 // Un campo que no acepta valores NULL debe contener un valor distinto de NULL al salir del constructor. Considere la posibilidad de agregar el modificador "required" o declararlo como un valor que acepta valores NULL.
#pragma warning disable CS8618 // Un campo que no acepta valores NULL debe contener un valor distinto de NULL al salir del constructor. Considere la posibilidad de agregar el modificador "required" o declararlo como un valor que acepta valores NULL.
        private CasoDeUsoObtenerDetalleConsultorio casoDeUso;
#pragma warning restore CS8618 // Un campo que no acepta valores NULL debe contener un valor distinto de NULL al salir del constructor. Considere la posibilidad de agregar el modificador "required" o declararlo como un valor que acepta valores NULL.



        [TestInitialize]
        public void Setup()
        {
            repositorio = Substitute.For<IRepositorioConsultorios>();
            
            casoDeUso = new CasoDeUsoObtenerDetalleConsultorio(repositorio);

        }

        [TestMethod]
        public async Task Handle_ConsultorioExiste_RetornaDto()
        {
            //preparación 
            var consultorio = new Consultorio("Consultorio");

            var id = consultorio.Id;

            repositorio.ObtenerPorId(id).Returns(consultorio);

            var consulta = new ConsultaObtenerDetalleConsultorio { Id = id };

            var resultado = await casoDeUso.Handle(consulta);

            Assert.IsNotNull(resultado);
            Assert.AreEqual(id, resultado.Id);
            Assert.AreEqual("Consultorio", resultado.Nombre);
        }
        [TestMethod]
        public async Task Handle_ConsultorioNoExiste_RetornaNull()
        {
            await Assert.ThrowsExactlyAsync<NotFoundException>(async () =>
            {

                var id = Guid.NewGuid();
                repositorio.ObtenerPorId(id).ReturnsNull();

                var consulta = new ConsultaObtenerDetalleConsultorio { Id = id };

                var resultado = await casoDeUso.Handle(consulta);

            });
        }



    }
}
