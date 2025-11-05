using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarbeApp.Application.DTOs
{
    public class AgendamentoResponseDto
    {
        public Guid Id { get; set; }
        public string ClienteNome { get; set; }
        public string Status { get; set; }
        public DateTime DataHoraInicio { get; set; }
    }
}
