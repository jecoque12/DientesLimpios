using DientesLimpios.Domain.Entities;
using DientesLimpios.Domain.Exceptions;
using DientesLimpios.Domain.ObjectValue;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Pruebas.Domain.Enitities
{
    [TestClass]
    public class CitaTest
    {
        private Guid _pacienteId = Guid.NewGuid();
        private Guid _dentistaId = Guid.NewGuid();
        private Guid _consultorioId = Guid.NewGuid();
        private IntervaloTiempo _intervaloTiempo = new IntervaloTiempo(
            DateTime.Now.AddHours(1),
            DateTime.Now.AddHours(2)
            );

        [TestMethod]
        public void Constructor_CitaValida_CreaCitaCorrectamente()
        {
            // Act
            var cita = new DientesLimpios.Domain.Entities.Cita(_pacienteId, _dentistaId, _consultorioId, _intervaloTiempo);
            // Assert
            Assert.IsNotNull(cita);
            Assert.AreEqual(_pacienteId, cita.PacienteId);
            Assert.AreEqual(_dentistaId, cita.DentistaId);
            Assert.AreEqual(_consultorioId, cita.ConsultorioId);
            Assert.AreEqual(_intervaloTiempo, cita.IntervaloDeTiempo);
            Assert.AreEqual(DientesLimpios.Domain.Enums.EstadoCita.Programada, cita.Estado);
        }

        [TestMethod]
        public void Constructor_FechaInicioMenorAFechaActual_LanzaException()
        {
            // Arrange
            var intervaloTiempo = new IntervaloTiempo(DateTime.Now.AddHours(-2), DateTime.Now.AddHours(-1));
            // Act & Assert
            Assert.ThrowsExactly<ExcepcionReglaDeNegocio>(
                () => new DientesLimpios.Domain.Entities.Cita(_pacienteId, _dentistaId, _consultorioId, intervaloTiempo)
                );

        }
        [TestMethod]
        public void Cancelar_CitaProgramada_CambiaEstadoACancelada()
        {
            // Arrange
            var cita = new Cita(_pacienteId, _dentistaId, _consultorioId, _intervaloTiempo);
            // Act
            cita.Cancelar();
            // Assert
            Assert.AreEqual(DientesLimpios.Domain.Enums.EstadoCita.Cancelada, cita.Estado);
        }
        [TestMethod]
        public void Cancelar_CitaNoProgramada_LanzaException()
        {
            // Arrange
            var cita = new Cita(_pacienteId, _dentistaId, _consultorioId, _intervaloTiempo);
            cita.Cancelar();
            // Act & Assert
            Assert.ThrowsExactly<ExcepcionReglaDeNegocio>(() => cita.Cancelar());
        }
        [TestMethod]
        public void Completada_CitaProgramada_CambiaEstadoACompletada()
        {
            // Arrange
            var cita = new Cita(_pacienteId, _dentistaId, _consultorioId, _intervaloTiempo);
            // Act
            cita.Completada();
            // Assert
            Assert.AreEqual(DientesLimpios.Domain.Enums.EstadoCita.Completada, cita.Estado);
        }
        [TestMethod]
        public void Completada_CitaNoProgramada_LanzaException()
        {
            // Arrange
            var cita = new Cita(_pacienteId, _dentistaId, _consultorioId, _intervaloTiempo);
            cita.Cancelar();
            // Act & Assert
            Assert.ThrowsExactly<ExcepcionReglaDeNegocio>(() => cita.Completada());
        }
    }
}
