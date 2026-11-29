namespace Helpdesk.Classes
{
    // Incidente: falha ou interrupcao de um servico (ex.: sistema fora do ar,
    // impressora parou de funcionar). Prazo curto e prioridade alta.
    public class Incidente : Chamado
    {
        private string servicoAfetado = "";
        private bool sistemaParado;

        public Incidente(int codigo, string titulo, string descricao, Solicitante solicitante, Categoria categoria,
                         string servicoAfetado, bool sistemaParado)
            : base(codigo, titulo, descricao, solicitante, categoria)
        {
            ServicoAfetado = servicoAfetado;
            this.sistemaParado = sistemaParado;
        }

        public string ServicoAfetado
        {
            get { return servicoAfetado; }
            private set
            {
                if (value == null)
                {
                    value = "";
                }
                value = value.Trim();

                if (value.Length < 2 || value.Length > 80)
                {
                    throw new ValidacaoException("Servico afetado", "deve ter entre 2 e 80 caracteres.");
                }

                servicoAfetado = value;
            }
        }

        public bool SistemaParado
        {
            get { return sistemaParado; }
        }

        // Prazo em horas.
        // Sistema parado: 4h, pois o servico precisa ser restaurado o quanto antes.
        // Sistema funcionando com falha (ainda da para trabalhar): 8h.
        public override int CalcularPrazo()
        {
            if (sistemaParado)
            {
                return 4;
            }
            return 8;
        }

        // Prioridade de 1 (baixa) a 5 (critica).
        // Incidente e sempre alta (4); se o sistema estiver parado, vira critica (5).
        public override int Prioridade()
        {
            if (sistemaParado)
            {
                return 5;
            }
            return 4;
        }

        public override string ToString()
        {
            string textoParado = "Nao";
            if (sistemaParado)
            {
                textoParado = "Sim";
            }
            return "Incidente - Servico afetado: " + servicoAfetado + " | Sistema parado: " + textoParado
                + " | Prazo: " + CalcularPrazo() + "h | Prioridade: " + Prioridade();
        }
    }
}
