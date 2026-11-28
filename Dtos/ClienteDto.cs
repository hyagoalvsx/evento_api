using System.ComponentModel.DataAnnotations;

namespace eventos_api.Dtos
{
    public class ClienteDto
    {
        [Required(ErrorMessage = "O campo 'nome' é obrigatório")]
        public required string Nome { get; set; }

        [Required(ErrorMessage = "O campo 'email' é obrigatório")]
        public required string Email { get; set; }

        public string? Telefone { get; set; }
    }
}