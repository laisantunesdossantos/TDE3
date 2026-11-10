namespace SistemaVendas.Services;

// Lançada quando uma validação de back-end falha; a mensagem vai direto para o usuário
public class RegraException : Exception
{
    public RegraException(string mensagem) : base(mensagem) { }
}
