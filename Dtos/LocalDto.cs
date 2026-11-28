using System.ComponentModel.DataAnnotations;

namespace eventos_api.Dtos
{
    public class LocalDto
    {
        [Required(ErrorMessage = "O campo 'nome' é obrigatório")]
        public required string Nome { get; set; }

        [Required(ErrorMessage = "O campo 'endereco' é obrigatório")]
        public required string Endereco { get; set; }

        [Required(ErrorMessage = "O campo 'capacidade' é obrigatório")]
        public int Capacidade { get; set; }
    }
}