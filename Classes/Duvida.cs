namespace Helpdesk.Classes
{
    // Duvida: pedido de orientacao ou esclarecimento
    // (ex.: como usar uma funcao do sistema). Prazo flexivel e prioridade baixa.
    public class Duvida : Chamado
    {
        private string topicoAssunto = "";

        public Duvida(int codigo, string titulo, string descricao, Solicitante solicitante, Categoria categoria,
                      string topicoAssunto)
            : base(codigo, titulo, descricao, solicitante, categoria)
        {
            TopicoAssunto = topicoAssunto;
        }

        public string TopicoAssunto
        {
            get { return topicoAssunto; }
            private set
            {
                if (value == null)
                {
                    value = "";
                }
                value = value.Trim();

                if (value.Length < 2 || value.Length > 80)
                {
                    throw new ValidacaoException("Topico do assunto", "deve ter entre 2 e 80 caracteres.");
                }

                topicoAssunto = value;
            }
        }

        // Prazo em horas.
        // Duvida nao interrompe o trabalho, entao tem o prazo mais flexivel: 72h (3 dias).
        public override int CalcularPrazo()
        {
            return 72;
        }

        // Prioridade de 1 (baixa) a 5 (critica).
        // Duvida e sempre baixa (1).
        public override int Prioridade()
        {
            return 1;
        }

        public override string ToString()
        {
            return "Duvida - Topico do assunto: " + topicoAssunto
                + " | Prazo: " + CalcularPrazo() + "h | Prioridade: " + Prioridade();
        }
    }
}
