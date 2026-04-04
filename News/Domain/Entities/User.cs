namespace News.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? CpfCnpj { get; set; }
        public string? Nome { get; set; }
        public string? Telefone { get; set; }
        public string Senha { get; set; } = string.Empty;
        public string? Sexo { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;
    }
}
    