using System;
using System.Collections.Generic;

namespace Helpdesk.Classes
{
    public abstract class Chamado
    {
        private int codigo;
        private string titulo = "";
        private string descricao = "";
        private Solicitante solicitante;
        private Categoria categoria;
        private Tecnico? tecnicoResponsavel;
        private string situacao = "Aberto";
        private DateTime dataAbertura;
        private List<RegistroDeAtendimento> historico;

        public Chamado(int codigo, string titulo, string descricao, Solicitante solicitante, Categoria categoria)
        {
            if (codigo <= 0)
            {
                throw new ValidacaoException("Código", "deve ser maior que zero.");
            }

            if (string.IsNullOrWhiteSpace(titulo))
            {
                throw new ValidacaoException("Título", "não pode estar vazio.");
            }

            string tituloTratado = titulo.Trim();
            if (tituloTratado.Length < 3 || tituloTratado.Length > 100)
            {
                throw new ValidacaoException("Título", "deve ter entre 3 e 100 caracteres.");
            }

            if (string.IsNullOrWhiteSpace(descricao))
            {
                throw new ValidacaoException("Descrição", "não pode estar vazia.");
            }

            string descricaoTratada = descricao.Trim();
            if (descricaoTratada.Length < 5 || descricaoTratada.Length > 500)
            {
                throw new ValidacaoException("Descrição", "deve ter entre 5 e 500 caracteres.");
            }

            if (solicitante == null)
            {
                throw new ValidacaoException("Solicitante", "é obrigatório.");
            }

            if (categoria == null)
            {
                throw new ValidacaoException("Categoria", "é obrigatória.");
            }

            categoria.VerificarSeEstaAtiva();

            this.codigo = codigo;
            this.titulo = tituloTratado;
            this.descricao = descricaoTratada;
            this.solicitante = solicitante;
            this.categoria = categoria;
            tecnicoResponsavel = null;
            situacao = "Aberto";
            dataAbertura = DateTime.Now;
            historico = new List<RegistroDeAtendimento>();
            historico.Add(new RegistroDeAtendimento("Abertura do chamado", "Chamado aberto na situação Aberto."));
        }

        public int Codigo
        {
            get { return codigo; }
        }

        public string Titulo
        {
            get { return titulo; }
        }

        public string Descricao
        {
            get { return descricao; }
        }

        public Solicitante Solicitante
        {
            get { return solicitante; }
        }

        public Categoria Categoria
        {
            get { return categoria; }
        }

        public Tecnico? TecnicoResponsavel
        {
            get { return tecnicoResponsavel; }
        }

        public string Situacao
        {
            get { return situacao; }
        }

        public DateTime DataAbertura
        {
            get { return dataAbertura; }
        }

        public List<RegistroDeAtendimento> Historico
        {
            get { return historico; }
        }

        public abstract int CalcularPrazo();

        public abstract int Prioridade();

        public void AtribuirTecnico(Tecnico tecnico)
        {
            if (situacao == "Fechado")
            {
                throw new HelpdeskException("Não é possível atribuir técnico a um chamado fechado.");
            }

            if (tecnico == null)
            {
                throw new ValidacaoException("Técnico", "é obrigatório.");
            }

            if (tecnicoResponsavel == tecnico)
            {
                throw new HelpdeskException("Este técnico já está atribuído a este chamado.");
            }

            if (!tecnico.PodeAtender())
            {
                throw new LimiteDeChamadosExcedidoException(tecnico.Nome, tecnico.LimiteDeChamados);
            }

            if (tecnicoResponsavel != null && situacao != "Resolvido" && tecnicoResponsavel.ChamadosEmAtendimento > 0)
            {
                tecnicoResponsavel.LiberarChamado();
            }

            tecnico.AssumirChamado();
            tecnicoResponsavel = tecnico;

            if (situacao == "Aberto")
            {
                situacao = "Em Atendimento";
            }

            historico.Add(new RegistroDeAtendimento("Atribuição de técnico", "Técnico " + tecnico.Nome + " assumiu o chamado.", tecnico));
        }

        public void AlterarSituacao(string novaSituacao, string observacao, Tecnico? tecnicoResponsavel = null)
        {
            if (situacao == "Fechado")
            {
                throw new HelpdeskException("Um chamado fechado não pode mais ser editado.");
            }

            if (string.IsNullOrWhiteSpace(novaSituacao))
            {
                throw new ValidacaoException("Situação", "não pode estar vazia.");
            }

            string situacaoTratada = novaSituacao.Trim();
            if (situacaoTratada != "Aberto" && situacaoTratada != "Em Atendimento" && situacaoTratada != "Resolvido" && situacaoTratada != "Fechado")
            {
                throw new ValidacaoException("Situação", "deve ser Aberto, Em Atendimento, Resolvido ou Fechado.");
            }

            if (string.IsNullOrWhiteSpace(observacao))
            {
                throw new ValidacaoException("Observação", "não pode estar vazia.");
            }

            string observacaoTratada = observacao.Trim();

            if (situacaoTratada == "Resolvido" || situacaoTratada == "Fechado")
            {
                if (situacao != "Resolvido" && this.tecnicoResponsavel != null && this.tecnicoResponsavel.ChamadosEmAtendimento > 0)
                {
                    this.tecnicoResponsavel.LiberarChamado();
                }
            }

            string situacaoAnterior = situacao;
            situacao = situacaoTratada;

            Tecnico? tecnicoDoRegistro = tecnicoResponsavel;
            if (tecnicoDoRegistro == null)
            {
                tecnicoDoRegistro = this.tecnicoResponsavel;
            }

            historico.Add(new RegistroDeAtendimento("Alteração de situação: " + situacaoAnterior + " -> " + situacao, observacaoTratada, tecnicoDoRegistro));
        }

        public DateTime CalcularDataLimite()
        {
            return dataAbertura.AddHours(CalcularPrazo());
        }

        public bool EstaVencido()
        {
            if (situacao == "Resolvido" || situacao == "Fechado")
            {
                return false;
            }

            if (DateTime.Now > CalcularDataLimite())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public override string ToString()
        {
            string nomeTecnico = "Não atribuído";
            if (tecnicoResponsavel != null)
            {
                nomeTecnico = tecnicoResponsavel.Nome;
            }

            string textoVencido = "Não";
            if (EstaVencido())
            {
                textoVencido = "Sim";
            }

            return "Chamado #" + codigo + " - " + titulo
                + " | Situação: " + situacao
                + " | Prioridade: " + Prioridade()
                + " | Prazo: " + CalcularPrazo() + "h"
                + " | Limite: " + CalcularDataLimite().ToString("dd/MM/yyyy HH:mm")
                + " | Vencido: " + textoVencido
                + " | Solicitante: " + solicitante.Nome
                + " | Categoria: " + categoria.Nome
                + " | Técnico: " + nomeTecnico;
        }
    }
}
