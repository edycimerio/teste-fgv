# Projeto da Solucao - Servico de Ordenacao de Livros

**Candidato:** Edynilson Batista
**Avaliacao:** FGV-TIC
**Data:** Janeiro/2026

---

## 1. Introducao

Este documento descreve o projeto e implementacao do Servico de Ordenacao de Livros, conforme especificado na avaliacao tecnica da FGV-TIC.

O servico permite ordenar uma colecao de livros por multiplos atributos (titulo, autor, ano de edicao), cada um com direcao configuravel (ascendente ou descendente).

---

## 2. Diagrama de Classes UML

*(Ver arquivo diagrama.png anexo)*

O diagrama apresenta os seguintes elementos:

- **BooksOrderer**: Interface principal do servico com metodo `Order(books)`
- **Book**: Tipo que representa um livro com titulo, autor e ano de edicao
- **BooksOrdererService**: Implementacao do servico de ordenacao
- **SortingRule**: Representa uma regra de ordenacao (atributo + direcao)
- **SortDirection**: Enumeracao com valores Ascending e Descending
- **BookComparer**: Comparador interno que aplica as regras de ordenacao
- **OrdenacaoException**: Excecao lancada quando as regras sao nulas

---

## 3. Descricao das Classes

### 3.1 BooksOrderer (Interface)

Interface publica do servico de ordenacao conforme diagrama UML fornecido.

```csharp
public interface BooksOrderer
{
    IEnumerable<Book> Order(IEnumerable<Book> books);
}
```

### 3.2 Book (Tipo)

Representa um livro com tres atributos conforme diagrama UML fornecido.

```csharp
public class Book
{
    public string Title { get; }
    public string AuthorName { get; }
    public int EditionYear { get; }
}
```

### 3.3 BooksOrdererService (Implementacao)

Implementacao do servico que suporta duas formas de configuracao:

1. **Via construtor** - para testes unitarios
2. **Via arquivo JSON** - para producao (sem alterar codigo)

### 3.4 SortingRule e SortDirection

Classes de suporte para definir regras de ordenacao dinamicas.

---

## 4. Decisoes de Projeto

### 4.1 Configuracao Externa via JSON

**Requisito:** "Sem alteracoes no codigo e por meio de um arquivo de configuracao, o projeto deve permitir configurar atributos e direcoes."

**Solucao:** Arquivo `appsettings.json` com estrutura:

```json
{
  "sortingRules": [
    { "attribute": "Title", "direction": "Ascending" },
    { "attribute": "AuthorName", "direction": "Ascending" }
  ]
}
```

**Justificativa:** JSON e formato padrao, legivel e suportado nativamente pelo .NET.

### 4.2 Uso de Reflection

**Problema:** Permitir ordenacao por qualquer atributo do Book sem hardcode.

**Solucao:** O BookComparer usa `System.Reflection` para acessar propriedades dinamicamente.

**Justificativa:** Permite adicionar novos atributos sem alterar o codigo do comparador.

### 4.3 Padrao IComparer<T>

**Problema:** Ordenacao por multiplos criterios com direcoes diferentes.

**Solucao:** Implementacao de `IComparer<Book>` que aplica as regras em sequencia.

**Justificativa:** Padrao do .NET Framework, integra com LINQ OrderBy.

### 4.4 Imutabilidade

**Decisao:** Book e SortingRule possuem propriedades somente-leitura.

**Justificativa:** Codigo mais seguro, previsivel e thread-safe.

---

## 5. Estrutura do Projeto

```
br.fgv.sln
|
+-- br.fgv/                      (Biblioteca principal)
|   +-- Book.cs                  (Entidade livro)
|   +-- BooksOrderer.cs          (Interface do servico)
|   +-- BooksOrdererService.cs   (Implementacao)
|   +-- BookComparer.cs          (Comparador dinamico)
|   +-- SortingRule.cs           (Regra de ordenacao)
|   +-- SortDirection.cs         (Enum de direcao)
|   +-- OrdenacaoException.cs    (Excecao customizada)
|   +-- appsettings.json         (Configuracao externa)
|
+-- br.fgv.Tests/                (Testes unitarios)
    +-- BooksOrdererTests.cs     (5 casos de teste)
```

---

## 6. Casos de Teste Implementados

Conforme documento de caso de teste fornecido:

| Caso | Regras de Ordenacao | Saida Esperada | Resultado |
|------|---------------------|----------------|-----------|
| 1 | Titulo ascendente | Livros 3, 4, 1, 2 | PASSOU |
| 2 | Autor ASC, Titulo DESC | Livros 1, 4, 3, 2 | PASSOU |
| 3 | Edicao DESC, Autor DESC, Titulo ASC | Livros 4, 1, 3, 2 | PASSOU |
| 4 | Nulo | OrdenacaoException | PASSOU |
| 5 | Conjunto vazio | Conjunto vazio | PASSOU |

---

## 7. Como Executar

### Compilar
```
dotnet build
```

### Executar Testes
```
dotnet test
```

---

## 8. Tecnologias Utilizadas

- .NET 8.0
- xUnit 2.6.2 (framework de testes)
- FluentAssertions 6.12.0 (assercoes fluentes)
- System.Text.Json (leitura de configuracao)
- System.Reflection (acesso dinamico a propriedades)

---

## 9. Conclusao

A solucao foi desenvolvida seguindo os principios solicitados:

- **Clareza e facilidade de manutencao** - codigo simples e bem documentado
- **Uso de elementos padroes** - recursos nativos do .NET Framework
- **Desacoplamento** - interface publica nao expoe detalhes de implementacao
- **Estado da arte** - uso de padroes de design conhecidos (Strategy, IComparer)
- **Correcao** - todos os casos de teste passam com sucesso
