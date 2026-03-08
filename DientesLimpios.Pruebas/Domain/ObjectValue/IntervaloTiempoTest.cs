using DientesLimpios.Domain.Exceptions;
using DientesLimpios.Domain.ObjectValue;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Pruebas.Domain.ObjectValue
{
    [TestClass]
    public class IntervaloTiempoTest
    {
        [TestMethod]
        public void Constructor_InicioMayorOIgualAlFin_LanzaException()
        {
            // Arrange
            DateTime inicio = DateTime.Now.AddHours(1);
            DateTime fin = DateTime.Now;
            // Act & Assert
            Assert.ThrowsExactly<ExcepcionReglaDeNegocio>(() => new IntervaloTiempo(inicio, fin));
        }

        [TestMethod]
        public void Constructor_InicioMenorAlFin_CreaIntervaloTiempoCorrectamente()
        {
            // Arrange
            DateTime inicio = DateTime.Now;
            DateTime fin = DateTime.Now.AddHours(1);
            // Act
            var intervaloTiempo = new IntervaloTiempo(inicio, fin);
            // Assert
            Assert.IsNotNull(intervaloTiempo);
            Assert.AreEqual(inicio, intervaloTiempo.Inicio);
            Assert.AreEqual(fin, intervaloTiempo.Fin);
        }
    }
}
