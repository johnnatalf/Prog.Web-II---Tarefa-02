using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // 1. Adicionado para liberar o atributo Column

namespace Projeto1_IF.Models
{
    public class Produto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        public string Nome { get; set; }

        [Column(TypeName = "decimal(18,2)")] // 2. Define a precisão correta no SQL Server (18 dígitos, 2 decimais)
        public decimal Preco { get; set; }
    }
}