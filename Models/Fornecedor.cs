using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LHPet.Models
{
    public class Fornecedor
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string CNPJ { get; set; }
        public string Email { get; set; }
        public Fornecedor(int id, string nome, string cnpj, string email)
        {
            this.Id = id;
            this.Nome = nome;
            this.CNPJ = cnpj;
            this.Email = email;
        }
    }
}