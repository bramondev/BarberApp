using BarbeApp.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarbeApp.Domain.Entities
{
    public class Cliente : BaseEntity
    {
        public string Nome { get; private set; }
        public Email Email { get; private set; }
        public Telefone Telefone { get; private set; }
        public string IdentityId { get; private set; } 
        public Cliente(string nome, string email, string telefone, string identityId)
        {
            Nome = nome;
            Email = new Email(email);
            Telefone = new Telefone(telefone);
            IdentityId = identityId;
        }

        
        private Cliente() { }
    }
}
