using System;
using System.Collections.Generic;

namespace Helpdesk.Classes
{
    public class CentralDeChamados
    {
        private List<Chamado> chamados = new List<Chamado>();
        private int proximoCodigo = 1;

        public int TotalDeChamados
        {
            get { return chamados.Count; }
        }

        public int ObterProximoCodigo()
        {
            return proximoCodigo;
        }

        public void AbrirChamado(Chamado chamado)
        {
            if (chamado == null)
            {
                throw new ValidacaoException("Chamado", "e obrigatorio.");
            }

            if (BuscarPorCodigo(chamado.Codigo) != null)
            {
                throw new HelpdeskException("Ja existe um chamado com o codigo " + chamado.Codigo + ".");
            }

            chamados.Add(chamado);

            if (chamado.Codigo >= proximoCodigo)
            {
                proximoCodigo = chamado.Codigo + 1;
            }
        }

        public Chamado? BuscarPorCodigo(int codigo)
        {
            for (int i = 0; i < chamados.Count; i++)
            {
                if (chamados[i].Codigo == codigo)
                {
                    return chamados[i];
                }
            }
            return null;
        }

        public void AtribuirTecnico(int codigoChamado, Tecnico tecnico)
        {
            if (tecnico == null)
            {
                throw new ValidacaoException("Tecnico", "e obrigatorio.");
            }

            Chamado? chamado = BuscarPorCodigo(codigoChamado);
            if (chamado == null)
            {
                throw new HelpdeskException("Chamado #" + codigoChamado + " nao encontrado.");
            }

            chamado.AtribuirTecnico(tecnico);
        }

        public List<Chamado> ListarVencidos()
        {
            List<Chamado> vencidos = new List<Chamado>();

            for (int i = 0; i < chamados.Count; i++)
            {
                if (chamados[i].EstaVencido())
                {
                    vencidos.Add(chamados[i]);
                }
            }

            return vencidos;
        }

        public List<Chamado> ListarTodos()
        {
            return new List<Chamado>(chamados);
        }
    }
}
