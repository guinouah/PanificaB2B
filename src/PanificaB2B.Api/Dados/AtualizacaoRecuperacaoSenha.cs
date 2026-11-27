using Microsoft.EntityFrameworkCore;

namespace PanificaB2B.Api.Dados;

public static class AtualizacaoRecuperacaoSenha
{
    public static async Task Aplicar(DistribuidoraDbContext db)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS "TokensRedefinicaoSenha" (
                "Id" TEXT NOT NULL PRIMARY KEY,
                "UsuarioId" TEXT NOT NULL REFERENCES "Usuarios" ("Id") ON DELETE CASCADE,
                "TokenHash" TEXT NOT NULL,
                "ExpiraEm" TEXT NOT NULL,
                "Usado" INTEGER NOT NULL
            );
            CREATE INDEX IF NOT EXISTS "IX_TokensRedefinicaoSenha_UsuarioId" ON "TokensRedefinicaoSenha" ("UsuarioId");
            CREATE INDEX IF NOT EXISTS "IX_TokensRedefinicaoSenha_TokenHash" ON "TokensRedefinicaoSenha" ("TokenHash");
            """);
        await tx.CommitAsync();
    }
}
