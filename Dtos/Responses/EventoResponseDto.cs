namespace eventos_api.Dtos.Responses
{
    public class EventoResponseDto
    {
        public int IdEvento { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public DateOnly Data { get; set; }
        public TimeOnly Horario { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? IdLocal { get; set; }
    }
}