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
            dataHora = DateTime.Now;
            this.descricaoAcao = descricaoAcao;
            this.observacao = observacao;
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
    }
}
