# Contributing

## Visão geral
Este documento descreve as práticas e padrões para contribuir com o projeto de gestão de exclusão de pesquisas NPS.

## Diretrizes de código
- Siga o arquivo `.editorconfig` na raiz do projeto.
- Linguagem principal: C# (.NET 8).
- Prefira código claro e testável; aplique princípios SOLID.

## Commits
- Use formato: `<tipo>(escopo): descrição curta` — tipos: `feat`, `fix`, `chore`, `docs`, `refactor`, `test`.
- Inclua corpo do commit quando necessário.

## Branching
- `main` — produção.
- `develop` — integração.
- Feature branches: `feature/<descrição>`.

## Pull Requests
- Abra PR contra `develop` (ou `main` para hotfix).
- Descreva objetivo, mudanças e como testar.
- Pelo menos 1 revisor (2 para mudanças críticas).

## Testes
- Escreva unit/integration tests conforme necessário.
- Objetivo de cobertura mínima: 70% nas áreas críticas.

## Segurança e privacidade
- Anexos podem conter dados sensíveis: criptografe em repouso e use controle de acesso.
- Nunca registre conteúdo sensível em logs.

## Deploy
- CI deve rodar build, testes e lint antes do merge.

## Contato
- Abra uma issue para dúvidas de padrão e marque um maintainer.
