using System.ComponentModel;

namespace Academico.Models
{
    public class Produto
    {
        public int Id { get; set; }

        public string Nome { get; set; }

        public int Estoque { get; set; }

        public decimal Preco { get; set; }

        public string Categoria { get; set; }
   
        public bool Ativo { get; set; } = true;
    }
}