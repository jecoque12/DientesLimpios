using DientesLimpios.Domain.Entities;
using DientesLimpios.Domain.Exceptions;
using DientesLimpios.Domain.ObjectValue;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Pruebas.Domain.Enitities
{
    [TestClass]
    public class ConsultorioTest
    {
        [TestMethod]
        public void Constructor_NombreVacio_LanzaException()
        {
            Assert.ThrowsExactly<ExcepcionReglaDeNegocio>(() => new Consultorio(string.Empty));
        }
        [TestMethod]
        public void Constructor_NombreValido_CreaConsultorioCorrectamente()
        {
            // Arrange
            string nombreValido = "Consultorio Central";
            // Act
            var consultorio = new Consultorio(nombreValido);
            // Assert
            Assert.IsNotNull(consultorio);
            Assert.AreEqual(nombreValido, consultorio.Nombre);
        }
    }
}
