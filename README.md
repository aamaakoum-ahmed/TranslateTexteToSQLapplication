# TranslateTexteToSQLapplication
> **Traduire le langage naturel (français) en requêtes SQL PostgreSQL**
> Projet NLP + Web Full-Stack + Data Engineering

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com)
[![Angular](https://img.shields.io/badge/Angular-18-DD0031?logo=angular)](https://angular.io)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-336791?logo=postgresql)](https://postgresql.org)
[![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker)](https://docker.com)

## Description
**TranslateTextToSQL** permet à tout utilisateur, même sans connaissance SQL,
de saisir une question en français et d'obtenir :
1. La **requête SQL** correspondante (générée par LLM)
2. L'**explication** en langage naturel
3. L'**exécution** sécurisée sur PostgreSQL
4. Le **résultat** sous forme de tableau, statistiques et graphiques
### Governance
- Les opérations **UPDATE / DELETE** nécessitent une **double autorisation**
  (règle des 2 personnes).
## Architecture
Angular18 --> ASP.NET CORE 8 API --> PostgreSQL 16
   |
LLM (OpenAI / Mistral / Ollama)
## Démarrage rapide
### Prérequis
- Docker Desktop
- .NET 8 SDK
- Node.js 20+ / Angular CLI 18
- Git
### Lancer la stack complète
```bash
git clone https://github.com/TON_USERNAME/TranslateTextToSQL.git
cd TranslateTextToSQL
docker compose up -d
