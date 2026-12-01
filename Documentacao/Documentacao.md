---
title: "Central de Chamados (Helpdesk)"
subtitle: "Trabalho Final de Programação Orientada por Objetos - PUC Minas Betim"
---

**Professor:** Jardell Fillipe da Silva
**Curso:** Análise e Desenvolvimento de Sistemas - 2º/2026

**Integrantes:**

- Arthur Moreira Silva (892226)
- Gabriel Lucas Souza de Oliveira (892896)
- Gustavo Venâncio Fonseca (893058)
- Lucas Henrique Souza (865704)
- Thulio Funayama (891452)

**Repositório:** https://github.com/GustavoFonsecaaaa/Trabalho-Pr-tico---Programa-o-Orientada-por-Objetos-PUC-Minas-

# 1. Descrição do projeto

O sistema é uma Central de Chamados (Helpdesk) para o suporte técnico de uma empresa. Ele recebe os chamados abertos pelos funcionários (solicitantes), distribui os chamados entre os técnicos e acompanha o prazo de cada um.

O programa roda no console, em C#, com um menu de opções numeradas. Os dados ficam em memória enquanto o programa está aberto.

# 2. Funcionalidades

| Opção | Funcionalidade | O que faz |
|---|---|---|
| 1 | Cadastrar solicitante | Cadastra quem abre chamados (nome, e-mail, setor e ramal). |
| 2 | Cadastrar técnico | Cadastra quem atende (nome, e-mail, especialidade e limite de chamados). |
| 3 | Cadastrar categoria | Cadastra o tema do chamado (ex.: Hardware, Rede, Acesso). |
| 4 | Listar cadastros | Mostra os solicitantes, técnicos e categorias cadastrados. |
| 5 | Abrir chamado | Abre um Incidente, uma Requisição ou uma Dúvida. |
| 6 | Atribuir técnico | Liga um técnico ao chamado, respeitando o limite dele. |
| 7 | Alterar situação | Muda o chamado entre Aberto, Em Atendimento, Resolvido e Fechado. |
| 8 | Consultar | Mostra o histórico de um chamado e lista os chamados vencidos. |
| 0 | Sair | Encerra o programa. |

# 3. Regras de negócio

1. **Cada tipo de chamado tem prazo e prioridade próprios** (tabela abaixo).
2. **Chamado fechado não pode ser editado.** Qualquer tentativa gera um erro.
3. **O técnico tem um limite de chamados em atendimento** (de 1 a 10). Ao atingir o limite, ele não recebe novos chamados.
4. **Toda mudança de situação entra no histórico**, com data, hora, técnico e observação.
5. **Categoria desativada não aceita chamados novos.**

## Prazo e prioridade de cada tipo

A prioridade vai de 1 (baixa) a 5 (crítica). O prazo é contado em horas a partir da abertura.

| Tipo | Situação | Prazo | Prioridade |
|---|---|---|---|
| Incidente | Sistema parado | 4 horas | 5 (crítica) |
| Incidente | Sistema funcionando com falha | 8 horas | 4 (alta) |
| Requisição | Aprovada pelo gestor | 24 horas | 3 (média) |
| Requisição | Sem aprovação do gestor | 48 horas | 2 (média-baixa) |
| Dúvida | Sempre | 72 horas | 1 (baixa) |

Um chamado está **vencido** quando passou da data limite (abertura + prazo) e ainda não foi resolvido nem fechado.
