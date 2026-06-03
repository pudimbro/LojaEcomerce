using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LojaEcomerce.Models
{
    [Table("tb_Usuario")]
    public class Usuario
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MaxLength(50)]
        [Column("Nome")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O email é obrigatório.")]
        [MaxLength(50)]
        [Column("Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [MaxLength(250)]
        [Column("Senha")]
        public string Senha { get; set; }

        [Required(ErrorMessage = "O nível é obrigatório.")]
        [MaxLength(50)]
        [Column("Nivel")]
        public string Nivel { get; set; }
    }
}
