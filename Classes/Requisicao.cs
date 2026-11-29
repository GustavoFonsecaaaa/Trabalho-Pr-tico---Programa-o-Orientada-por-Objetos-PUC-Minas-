namespace Helpdesk.Classes
{
    // Requisicao: pedido de um novo servico, acesso ou recurso
    // (ex.: liberar acesso a um sistema, instalar um programa).
    // Prazo intermediario e prioridade media.
    public class Requisicao : Chamado
    {
        private string recursoSolicitado = "";
        private bool aprovadoGestor;

        public Requisicao(int codigo, string titulo, string descricao, Solicitante solicitante, Categoria categoria,
                          string recursoSolicitado, bool aprovadoGestor)
            : base(codigo, titulo, descricao, solicitante, categoria)
        {
            RecursoSolicitado = recursoSolicitado;
            this.aprovadoGestor = aprovadoGestor;
        }

        public string RecursoSolicitado
        {
            get { return recursoSolicitado; }
            private set
            {
                if (value == null)
                {
                    value = "";
                }
                value = value.Trim();

                if (value.Length < 2 || value.Length > 80)
                {
                    throw new ValidacaoException("Recurso solicitado", "deve ter entre 2 e 80 caracteres.");
                }

                recursoSolicitado = value;
            }
        }

        public bool AprovadoGestor
        {
            get { return aprovadoGestor; }
        }

        // Prazo em horas.
        // Ja aprovada pelo gestor: 24h (1 dia) para disponibilizar o recurso.
        // Ainda sem aprovacao: 48h, somando mais 24h para o gestor aprovar.
        public override int CalcularPrazo()
        {
            if (aprovadoGestor)
            {
                return 24;
            }
            return 48;
        }

        // Prioridade de 1 (baixa) a 5 (critica).
        // Requisicao aprovada ja pode ser atendida: media (3).
        // Sem aprovacao ainda depende do gestor: media-baixa (2).
        public override int Prioridade()
        {
            if (aprovadoGestor)
            {
                return 3;
            }
            return 2;
        }

        public override string ToString()
        {
            string textoAprovado = "Nao";
            if (aprovadoGestor)
            {
                textoAprovado = "Sim";
            }
            return "Requisicao - Recurso solicitado: " + recursoSolicitado + " | Aprovado pelo gestor: " + textoAprovado
                + " | Prazo: " + CalcularPrazo() + "h | Prioridade: " + Prioridade();
        }
    }
}
