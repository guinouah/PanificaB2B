using PanificaB2B.Contratos;

namespace PanificaB2B.Api.Modelos;

public sealed class TokenRedefinicaoSenha
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UsuarioId { get; set; }
    public string TokenHash { get; set; } = "";
    public DateTimeOffset ExpiraEm { get; set; }
    public bool Usado { get; set; }
}
