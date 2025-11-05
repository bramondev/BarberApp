using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BarbeApp.Application.Features.Agendamentos.Commands
{
    public class CriarAgendamentoCommand : IRequest<Guid>
    {
        
        public Guid ClienteId { get; set; }
        public Guid BarbeiroId { get; set; }
        public Guid ServicoId { get; set; }
        public DateTime DataHoraInicio { get; set; }
    }

    
}
