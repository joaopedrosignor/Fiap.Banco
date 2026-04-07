using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Fiap.Banco.API.Models


{
    public class Banco
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idBanco { get; set; }

        public string nameBanco { get; set; }

        public DateTime dtCriacao { get; set; }

        public string CEP { get; set; }
    }
}
