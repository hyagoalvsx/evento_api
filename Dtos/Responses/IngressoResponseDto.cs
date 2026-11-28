namespace eventos_api.Dtos.Responses
{
    public class IngressoResponseDto
    {
        public int IdIngresso { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public string Status { get; set; } = string.Empty;
        public int IdEvento { get; set; }
        public int? IdCliente { get; set; }
    }
}