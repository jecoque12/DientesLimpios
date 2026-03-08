using DientesLimpios.Domain.Exceptions;
using DientesLimpios.Domain.ObjectValue;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Domain.Entities
{
    public class Cita
    {
        public Guid Id { get; private set; }
        public Guid PacienteId { get; private set; }
        public Guid DentistaId { get; private set; }
        public Guid ConsultorioId { get; private set; }
        public IntervaloTiempo? IntervaloDeTiempo { get; private set; }
        public Enums.EstadoCita Estado { get; private set; }
        public Paciente? Paciente { get; private set; }
        public Dentista? Dentista { get; private set; }
        public Consultorio? Consultorio { get; private set; }

        public Cita(Guid pacienteId, Guid dentistaId, Guid consultorioId, IntervaloTiempo intervaloTiempo)
        {
            if(intervaloTiempo.Inicio < DateTime.Now)
            {
                throw new ExcepcionReglaDeNegocio("La fecha de inicio debe ser mayor a la fecha actual");
            }

            Id = Guid.CreateVersion7();
            PacienteId = pacienteId;
            DentistaId = dentistaId;
            ConsultorioId = consultorioId;
            Estado = Enums.EstadoCita.Programada;
            IntervaloDeTiempo = intervaloTiempo;

        }

        public void Cancelar()
        {
            if (Estado != Enums.EstadoCita.Programada)
            {
                throw new ExcepcionReglaDeNegocio("La cita debe estar programada");
            }
            Estado = Enums.EstadoCita.Cancelada;
        }
        public void Completada()
        {
            if(Estado != Enums.EstadoCita.Programada)
            {
                throw new ExcepcionReglaDeNegocio("La cita debe estar programada");
            }
            Estado = Enums.EstadoCita.Completada;
        }
    }
}
