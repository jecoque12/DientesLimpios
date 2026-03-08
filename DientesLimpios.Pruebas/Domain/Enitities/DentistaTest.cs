using DientesLimpios.Domain.Entities;
using DientesLimpios.Domain.Exceptions;
using DientesLimpios.Domain.ObjectValue;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Pruebas.Domain.Enitities
{
    [TestClass]
    public class DentistaTest
    {
        [TestMethod]
        public void Constructor_NombreVacio_LanzaException()
        {
            Assert.ThrowsExactly<ExcepcionReglaDeNegocio>(() =>
            new Dentista(string.Empty, new Email("jecoque@gestair.com")));
        }
        [TestMethod]
        public void Constructor_EmailNull_LanzaException()
        {
            Assert.ThrowsExactly<ExcepcionReglaDeNegocio>(() =>
            new Dentista("Juan", null!));
        }
    }
}
