using System;

namespace Helpdesk.Classes
{
    public class RegistroDeAtendimento
    {
        private DateTime dataHora;
        private string descricaoAcao;
        private string observacao;
        private Tecnico? tecnicoResponsavel;

        public RegistroDeAtendimento(string descricaoAcao, string observacao, Tecnico? tecnicoResponsavel = null)
        {
            if (string.IsNullOrWhiteSpace(descricaoAcao))
            {
                throw new ValidacaoException("Descrição da ação", "não pode estar vazia.");
            }

            if (string.IsNullOrWhiteSpace(observacao))
            {
                throw new ValidacaoException("Observação", "não pode estar vazia.");
            }

            dataHora = DateTime.Now;
            this.descricaoAcao = descricaoAcao.Trim();
            this.observacao = observacao.Trim();
            this.tecnicoResponsavel = tecnicoResponsavel;
        }

        public DateTime DataHora
        {
            get { return dataHora; }
        }

        public string DescricaoAcao
        {
            get { return descricaoAcao; }
        }

        public string Observacao
        {
            get { return observacao; }
        }

        public Tecnico? TecnicoResponsavel
        {
            get { return tecnicoResponsavel; }
        }

        public override string ToString()
        {
            string responsavel = "Sistema / Sem técnico";
            if (tecnicoResponsavel != null)
            {
                responsavel = tecnicoResponsavel.Nome;
            }

            return "[" + dataHora.ToString("dd/MM/yyyy HH:mm") + "] " + descricaoAcao + " | Técnico: " + responsavel + " | Observação: " + observacao;
        }
    }
}
