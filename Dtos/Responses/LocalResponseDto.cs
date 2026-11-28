namespace eventos_api.Dtos.Responses
{
    public class LocalResponseDto
    {
        public int IdLocal { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public int Capacidade { get; set; }
    }
}