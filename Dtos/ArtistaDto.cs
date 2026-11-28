using System.ComponentModel.DataAnnotations;

namespace eventos_api.Dtos
{
    public class ArtistaDto
    {
        [Required(ErrorMessage = "O campo 'nomeArtistico' é obrigatório")]
        public required string NomeArtistico { get; set; }

        [Required(ErrorMessage = "O campo 'nomeCompleto' é obrigatório")]
        public required string NomeCompleto { get; set; }

        public string? GeneroMusical { get; set; }
    }
}