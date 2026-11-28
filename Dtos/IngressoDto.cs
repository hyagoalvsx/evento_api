using System.ComponentModel.DataAnnotations;

namespace eventos_api.Dtos
{
    public class IngressoDto
    {
        [Required(ErrorMessage = "O campo 'tipo' é obrigatório")]
        public required string Tipo { get; set; }

        [Required(ErrorMessage = "O campo 'preco' é obrigatório")]
        public decimal Preco { get; set; }

        [Required(ErrorMessage = "O campo 'status' é obrigatório")]
        public required string Status { get; set; }

        [Required(ErrorMessage = "O campo 'idEvento' é obrigatório")]
        public int IdEvento { get; set; }

        public int? IdCliente { get; set; }
    }
}