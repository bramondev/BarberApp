using BarbeApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarbeApp.Domain.Interfaces
{
    public interface IAgendamentoRepository
    {
        Task<Agendamento> GetByIdAsync(Guid id);
        Task AddAsync(Agendamento agendamento);
        
    }
}
