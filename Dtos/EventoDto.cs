using System.ComponentModel.DataAnnotations;

namespace eventos_api.Dtos
{
    public class EventoDto
    {
        [Required(ErrorMessage = "O campo 'nome' é obrigatório")]
        public required string Nome { get; set; }

        public string? Descricao { get; set; }

        [Required(ErrorMessage = "O campo 'data' é obrigatório")]
        public DateOnly Data { get; set; }

        [Required(ErrorMessage = "O campo 'horario' é obrigatório")]
        public TimeOnly Horario { get; set; }

        [Required(ErrorMessage = "O campo 'status' é obrigatório")]
        public required string Status { get; set; }

        public int? IdLocal { get; set; }
    }
}