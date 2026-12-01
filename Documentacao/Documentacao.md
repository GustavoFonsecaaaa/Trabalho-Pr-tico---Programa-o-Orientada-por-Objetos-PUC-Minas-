---
title: "Central de Chamados (Helpdesk)"
subtitle: "Trabalho Final de Programação Orientada por Objetos - PUC Minas Betim"
---

**Professor:** Jardell Fillipe da Silva\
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

# 4. Arquitetura do sistema

O projeto é um único programa de console em C# (.NET 8), dividido em duas partes:

```
Program.cs              -> menu do console (entrada e saída)
Classes/                -> regras do sistema
  Pessoa.cs               classe abstrata (base de Tecnico e Solicitante)
  Tecnico.cs              técnico e controle do limite de chamados
  Solicitante.cs          quem abre os chamados
  Categoria.cs            tema do chamado
  Chamado.cs              classe abstrata (base dos tipos de chamado)
  Incidente.cs            tipo de chamado: falha ou serviço parado
  Requisicao.cs           tipo de chamado: pedido de acesso ou recurso
  Duvida.cs               tipo de chamado: pedido de orientação
  RegistroDeAtendimento.cs  um item do histórico do chamado
  CentralDeChamados.cs    guarda os chamados e lista os vencidos
  HelpdeskException.cs    erro base do sistema
  ValidacaoException.cs   erro de dado inválido
  LimiteDeChamadosExcedidoException.cs  erro de técnico no limite
```

## Responsabilidade de cada parte

- **Program.cs (menu):** mostra as opções, lê o que o usuário digita, chama as classes e mostra o resultado. Guarda as listas de solicitantes, técnicos e categorias. Não tem regra de negócio.
- **Classes de cadastro** (`Pessoa`, `Tecnico`, `Solicitante`, `Categoria`): guardam os dados e validam cada campo.
- **Classes de chamado** (`Chamado`, `Incidente`, `Requisicao`, `Duvida`): guardam o chamado, calculam prazo e prioridade e controlam a mudança de situação.
- **RegistroDeAtendimento:** guarda cada ação feita no chamado (data, ação, técnico e observação).
- **CentralDeChamados:** guarda a lista de chamados, busca por código, atribui técnico e lista os vencidos.
- **Exceções:** avisam quando uma regra é quebrada. O menu trata todas com `try/catch` e mostra a mensagem sem fechar o programa.

## Fluxo de uso

1. O usuário cadastra solicitantes, técnicos e categorias.
2. Abre um chamado escolhendo o tipo, o solicitante e a categoria. O chamado nasce **Aberto** e o primeiro registro entra no histórico.
3. Atribui um técnico. O chamado passa para **Em Atendimento** e conta no limite do técnico.
4. Altera a situação para **Resolvido** ou **Fechado**. O técnico fica livre para outro chamado.
5. Consulta o histórico ou a lista de chamados vencidos.

# 5. Diagrama de classes

![Diagrama de classes do sistema](diagrama-de-classes.png)

**Como ler o diagrama:**

- Seta com **triângulo vazio**: herança (a classe de baixo herda da de cima).
- Seta **simples**: a classe usa a outra (associação), com a quantidade ao lado.
- **Losango cheio**: composição. O histórico pertence ao chamado e não existe sem ele.
- **Losango vazio**: agregação. A central guarda os chamados.
- Nome em *itálico*: classe ou método abstrato.
- `-` é privado e `+` é público.

## Relacionamentos

| Classe | Relacionamento | Classe | Quantidade |
|---|---|---|---|
| Tecnico | herda de | Pessoa | - |
| Solicitante | herda de | Pessoa | - |
| Incidente, Requisicao, Duvida | herdam de | Chamado | - |
| Chamado | é aberto por | Solicitante | 1 |
| Chamado | pertence a | Categoria | 1 |
| Chamado | é atendido por | Tecnico | 0 ou 1 |
| Chamado | tem um histórico de | RegistroDeAtendimento | 1 ou mais |
| RegistroDeAtendimento | registra o | Tecnico | 0 ou 1 |
| CentralDeChamados | guarda | Chamado | 0 ou mais |
| ValidacaoException, LimiteDeChamadosExcedidoException | herdam de | HelpdeskException | - |

# 6. Os quatro pilares da POO no código

## 6.1 Abstração

| Onde | Como |
|---|---|
| `Chamado` (Chamado.cs) | Classe `abstract`. Todo chamado precisa ser de um tipo (Incidente, Requisição ou Dúvida), então não se cria um `Chamado` genérico. |
| `Chamado.CalcularPrazo()` e `Chamado.Prioridade()` | Métodos `abstract`, sem corpo. Cada tipo de chamado é obrigado a dizer o seu prazo e a sua prioridade. |
| `Pessoa` (Pessoa.cs) | Classe `abstract`. No sistema ninguém é só "pessoa": é técnico ou solicitante. |
| `Pessoa.Papel()` | Método `abstract`. Cada filha diz o seu papel no sistema. |

Ficaram de fora do modelo detalhes que não mudam o atendimento, como as peças do computador ou a rede. Essas informações vão na descrição ou na observação do chamado.

## 6.2 Encapsulamento

Todos os atributos das classes são `private`. Quem está fora da classe só lê os dados pelas propriedades, e só altera pelos `set` ou pelos métodos, que validam antes.

| Onde | Como |
|---|---|
| `Pessoa.Nome`, `Pessoa.Email` | O `set` valida o valor antes de guardar. |
| `Tecnico.ChamadosEmAtendimento` | Só tem `get`. O número só muda por `AssumirChamado()` e `LiberarChamado()`, que respeitam o limite. |
| `Categoria.Ativa` | Só tem `get`. Muda apenas por `Ativar()` e `Desativar()`. |
| `Chamado.Situacao` | Só tem `get`. Muda apenas por `AlterarSituacao()`, que bloqueia chamado fechado e grava no histórico. |
| `Chamado.TecnicoResponsavel` | Só tem `get`. Muda apenas por `AtribuirTecnico()`, que confere o limite do técnico. |

## 6.3 Herança

| Classe mãe | Classes filhas | O que cada filha acrescenta |
|---|---|---|
| `Pessoa` | `Tecnico` | especialidade, limite de chamados, chamados em atendimento |
| `Pessoa` | `Solicitante` | setor e ramal |
| `Chamado` | `Incidente` | serviço afetado e se o sistema está parado |
| `Chamado` | `Requisicao` | recurso solicitado e se foi aprovada pelo gestor |
| `Chamado` | `Duvida` | tópico do assunto |
| `HelpdeskException` | `ValidacaoException`, `LimiteDeChamadosExcedidoException` | tipos de erro diferentes |

As filhas chamam o construtor da mãe com `: base(...)`, aproveitando as validações que já estão lá.

## 6.4 Polimorfismo

| Método | Classe | Resultado |
|---|---|---|
| `CalcularPrazo()` | `Incidente` | 4h se o sistema estiver parado, senão 8h |
| `CalcularPrazo()` | `Requisicao` | 24h se aprovada pelo gestor, senão 48h |
| `CalcularPrazo()` | `Duvida` | sempre 72h |
| `Prioridade()` | `Incidente` | 5 se o sistema estiver parado, senão 4 |
| `Prioridade()` | `Requisicao` | 3 se aprovada, senão 2 |
| `Prioridade()` | `Duvida` | sempre 1 |
| `Papel()` | `Tecnico` / `Solicitante` | "Tecnico" / "Solicitante" |
| `ToString()` | todas as classes | cada uma mostra os seus próprios dados |

**Exemplo:** `Chamado.EstaVencido()` chama `CalcularDataLimite()`, que chama `CalcularPrazo()`. O `Chamado` não sabe qual tipo de chamado é, mas na hora de rodar o C# usa a versão certa de `CalcularPrazo()`. Por isso a `CentralDeChamados.ListarVencidos()` percorre uma única lista de `Chamado` e funciona para os três tipos.

# 7. Validações e tratamento de exceções

## Validações de cada propriedade

| Classe | Campo | Regra |
|---|---|---|
| Pessoa | Id | maior que zero |
| Pessoa | Nome | de 3 a 80 caracteres, só letras e espaços |
| Pessoa | E-mail | formato nome@dominio.com, guardado em minúsculas |
| Tecnico | Especialidade | de 3 a 50 caracteres |
| Tecnico | Limite de chamados | de 1 a 10, e não pode ficar menor que os chamados em atendimento |
| Solicitante | Setor | de 2 a 50 caracteres |
| Solicitante | Ramal | opcional; se informado, de 3 a 5 números |
| Categoria | Nome | de 3 a 40 caracteres |
| Categoria | Descrição | até 200 caracteres |
| Chamado | Título | de 3 a 100 caracteres |
| Chamado | Descrição | de 5 a 500 caracteres |
| Chamado | Solicitante e categoria | obrigatórios; a categoria precisa estar ativa |
| Chamado | Situação | só Aberto, Em Atendimento, Resolvido ou Fechado |
| Incidente | Serviço afetado | de 2 a 80 caracteres |
| Requisicao | Recurso solicitado | de 2 a 80 caracteres |
| Duvida | Tópico do assunto | de 2 a 80 caracteres |
| RegistroDeAtendimento | Ação e observação | não podem ficar vazias |

## Validações no menu

- `LerInteiro()` repete a pergunta até o usuário digitar um número inteiro.
- `LerTextoObrigatorio()` repete a pergunta até o usuário digitar um texto que não seja vazio.
- `LerSimOuNao()` só aceita 1 (Sim) ou 2 (Não).

## Exceções próprias

| Exceção | Quando acontece |
|---|---|
| `HelpdeskException` | Base de todas. Ex.: editar chamado fechado, abrir chamado em categoria desativada. |
| `ValidacaoException` | Um campo não passou na validação. Guarda o nome do campo. |
| `LimiteDeChamadosExcedidoException` | O técnico já está no limite de chamados. |

No `Program.cs`, cada opção do menu fica dentro de um `try`. Os `catch` vão do erro mais específico para o mais geral (`ValidacaoException`, `LimiteDeChamadosExcedidoException`, `HelpdeskException` e por fim `Exception`). Assim o usuário vê uma mensagem clara e o programa continua aberto.

# 8. Itens opcionais

Nesta versão não foram implementados itens opcionais (persistência em arquivo, interface gráfica ou padrões de projeto). Os dados ficam em memória enquanto o programa está aberto.

# 9. Como compilar e executar

É preciso ter o .NET 8 SDK instalado. Na pasta do projeto:

```
dotnet build
dotnet run
```

Nenhuma biblioteca externa foi usada.
