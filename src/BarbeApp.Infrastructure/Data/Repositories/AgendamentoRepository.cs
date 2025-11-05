using BarbeApp.Domain.Entities;
using BarbeApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BarbeApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarbeApp.Infrastructure.Data.Repositories
{
    
    public class AgendamentoRepository : IAgendamentoRepository
    {
        private readonly BarbeAppContext _context;

        public AgendamentoRepository(BarbeAppContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Agendamento agendamento)
        {
            await _context.Agendamentos.AddAsync(agendamento);
        }

       
        public async Task<Agendamento> GetByIdAsync(Guid id)
        {
            
            return await _context.Agendamentos
                                 .Include(a => a.Cliente)
                                 .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}

