namespace eventos_api.Dtos.Responses
{
    public class ArtistaResponseDto
    {
        public int IdArtista { get; set; }
        public string NomeArtistico { get; set; } = string.Empty;
        public string NomeCompleto { get; set; } = string.Empty;
        public string? GeneroMusical { get; set; }
    }
}