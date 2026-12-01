# Central de Chamados (Helpdesk)

> Trabalho Prático da disciplina de Programação Orientada por Objetos  
> Curso de Análise e Desenvolvimento de Sistemas – PUC Minas (Campus Betim)  
> Professor: Jardell Fillipe da Silva  

---

## 📖 Descrição do Sistema
O **Sistema de Central de Chamados (Helpdesk)** é uma solução desenvolvida sob os pilares da Programação Orientada a Objetos (POO) para gerenciar o ciclo de vida de tickets de suporte técnico dentro de uma organização. A aplicação é responsável por receber solicitações dos usuários, distribuí-las entre a equipe técnica conforme a capacidade de atendimento e monitorar ativamente os prazos de resolução acordados (SLA).

---

## 👥 Integrantes do Grupo
* Gustavo Venâncio Fonseca - Matrícula: 893058
* Gabriel Lucas Souza de Oliveira - Matrícula: 892896
* Arthur Moreira Silva - Matrícula: 892226
* Lucas Henrique Souza - Matrícula: 865704

---

## ⚙️ Funcionalidades Principais
- **Abertura de Chamados:** Cadastro de novos tickets com classificação adequada por categoria e tipo.
- **Distribuição e Atribuição:** Vinculação de tickets a técnicos responsáveis, respeitando limites operacionais.
- **Gestão de Ciclo de Vida:** Controle e atualização de estados do chamado (*Aberto*, *Em Atendimento*, *Resolvido*, *Fechado*).
- **Rastreabilidade e Histórico:** Registro cronológico de todas as alterações de situação e interações técnicas.
- **Monitoramento de SLA:** Identificação e listagem automatizada de chamados vencidos ou próximos do prazo-limite.

---

## 📌 Regras de Negócio Fundamentais
1. **Prazos Customizados por Tipo:** Cada tipo específico de chamado possui cálculo de prazo e prioridade próprios.
2. **Imutabilidade de Chamados Fechados:** Uma vez com a situação definida como *Fechado*, o chamado não pode mais ser editado.
3. **Capacidade Operacional do Técnico:** Cada técnico possui um limite máximo de chamados simultâneos no estado *Em Atendimento*.
4. **Log de Auditoria Obrigatório:** Qualquer transição de situação do ticket gera compulsoriamente uma entrada no histórico do atendimento.

---

## ▶️ Como Compilar e Executar

**Pré-requisito:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) instalado.

1. Clone o repositório:
   ```
   git clone https://github.com/GustavoFonsecaaaa/Trabalho-Pr-tico---Programa-o-Orientada-por-Objetos-PUC-Minas-.git
   ```
2. Entre na pasta do projeto:
   ```
   cd Trabalho-Pr-tico---Programa-o-Orientada-por-Objetos-PUC-Minas-
   ```
3. Compile:
   ```
   dotnet build
   ```
4. Execute:
   ```
   dotnet run
   ```

O menu aparece no console. Digite o número da opção e aperte Enter. A opção `0` encerra o programa.

---

## 📁 Estrutura do Projeto
```
Program.cs        -> menu do console
Classes/          -> classes do sistema (Pessoa, Tecnico, Solicitante, Categoria,
                     Chamado, Incidente, Requisicao, Duvida, RegistroDeAtendimento,
                     CentralDeChamados e as exceções)
Documentacao/     -> documentação em PDF e diagrama de classes
```

---

## 📄 Documentação
A documentação completa, com o diagrama de classes e onde cada pilar da POO foi aplicado, está em [`Documentacao/Documentacao.pdf`](Documentacao/Documentacao.pdf).

---

## 🙋 O Que Cada Integrante Fez
- **Gustavo Venâncio Fonseca:** criou o repositório, o menu do console com as validações de entrada e os cadastros, e as classes `Chamado` e `RegistroDeAtendimento`.
- **Gabriel Lucas Souza de Oliveira:** criou as classes `Pessoa`, `Tecnico`, `Solicitante` e `Categoria`, as exceções do sistema, a documentação em PDF, o diagrama de classes e o README.
- **Arthur Moreira Silva:** criou as subclasses `Incidente`, `Requisicao` e `Duvida`, com as regras de prazo e prioridade.
- **Lucas Henrique Souza:** criou a classe `CentralDeChamados`, com abertura, busca, atribuição e listagem de chamados vencidos.
