using BarbeApp.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarbeApp.Domain.ValueObjects
{
    public class Telefone
    {
        public string Numero { get; private set; }

        public Telefone(string numero)
        {
            
            var apenasDigitos = new string(numero.Where(char.IsDigit).ToArray());
            if (apenasDigitos.Length < 10 || apenasDigitos.Length > 11)
            {
                throw new DomainException("O número de telefone deve ter 10 ou 11 dígitos.");
            }
            Numero = apenasDigitos;
        }
    }
}
