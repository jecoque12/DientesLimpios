using DientesLimpios.Domain.Exceptions;
using DientesLimpios.Domain.ObjectValue;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Pruebas.Domain.ObjectValue
{
    [TestClass]
    public class EmailTest
    {
        [TestMethod]
        public void Constructor_EmailNull_LanzaException()
        {
            Assert.ThrowsExactly<ExcepcionReglaDeNegocio>(() => new Email(null!));
        }
        [TestMethod]
        public void Constructor_EmailSinArroba_LanzaException()
        {
            Assert.ThrowsExactly<ExcepcionReglaDeNegocio>(() => new Email("email.com"));
        }
        [TestMethod]
        public void Constructor_EmailValido_CreaEmailCorrectamente()
        {
            // Arrange
            string emailValido = "usuario@dominio.com";

            // Act
            var email = new Email(emailValido);

            // Assert
            Assert.IsNotNull(email);
            Assert.AreEqual(emailValido, email.Value);
        }
    }
}
