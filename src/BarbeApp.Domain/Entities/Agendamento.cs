using BarbeApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarbeApp.Domain.Entities
{
    public class Agendamento : BaseEntity
    {
        public Guid ClienteId { get; private set; }
        public Cliente Cliente { get; private set; } 
        public Guid BarbeiroId { get; private set; }
        
        public DateTime DataHoraInicio { get; private set; }
        public AgendamentoStatus Status { get; private set; }

        public Agendamento(Guid clienteId, Guid barbeiroId, DateTime dataHoraInicio)
        {
            ClienteId = clienteId;
            BarbeiroId = barbeiroId;
            DataHoraInicio = dataHoraInicio;
            Status = AgendamentoStatus.Pendente;
        }
        private Agendamento() { }
    }
}
