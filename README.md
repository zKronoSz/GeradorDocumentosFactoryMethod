# Gerador de Documentos com Factory Method em C#

Projeto desenvolvido para a disciplina de **Padrões de Projeto de Software**, do curso de **Análise e Desenvolvimento de Sistemas**, com o objetivo de aplicar os princípios **SOLID** e o padrão criacional **Factory Method** em uma aplicação prática em C#.

## Objetivo

Este projeto simula um sistema simples de geração de documentos nos formatos:

- PDF
- Word
- HTML

A proposta principal foi refatorar uma solução procedural para uma estrutura orientada a objetos mais organizada, reutilizável e fácil de manter.

## Cenário escolhido

O cenário utilizado foi o de um **Gerador de Documentos**, no qual o usuário escolhe, via console, qual tipo de documento deseja gerar.

A partir dessa escolha, o sistema utiliza uma fábrica específica para instanciar o objeto correto, sem que a classe principal precise depender diretamente das implementações concretas.

## Tecnologias utilizadas

- C#
- .NET
- Visual Studio 2022

## Estrutura do projeto

```text
GeradorDocumentos
├── Core
│   └── IDocumento.cs
├── Documentos
│   ├── DocumentoHtml.cs
│   ├── DocumentoPdf.cs
│   └── DocumentoWord.cs
├── Fabrica
│   ├── DocumentoFabrica.cs
│   ├── HtmlFabrica.cs
│   ├── PdfFabrica.cs
│   └── WordFabrica.cs
└── Program.cs
