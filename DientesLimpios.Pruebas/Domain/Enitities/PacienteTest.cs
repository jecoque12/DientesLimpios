using DientesLimpios.Domain.Entities;
using DientesLimpios.Domain.Exceptions;
using DientesLimpios.Domain.ObjectValue;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Pruebas.Domain.Enitities
{

    [TestClass]
    public class PacienteTest
    {
        [TestMethod]
        public void Constructor_NombreVacio_LanzaException()
        {
            Assert.ThrowsExactly<ExcepcionReglaDeNegocio>(() =>
            new Paciente(string.Empty, new Email("jecoque@gestair.com")));
        }
        [TestMethod]
        public void Constructor_EmailNull_LanzaException()
        {
            Assert.ThrowsExactly<ExcepcionReglaDeNegocio>(() =>
            new Paciente("Juan", null!));
        }
    }
}
