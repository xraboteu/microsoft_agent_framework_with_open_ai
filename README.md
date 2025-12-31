# Exemple Microsoft Agent Framework avec OpenAI

Exemple minimal d'utilisation de Microsoft Agent Framework avec l'API OpenAI publique.

## Prérequis

- .NET 10 SDK
- Clé API OpenAI valide

## Dépendances

Ce projet utilise les packages NuGet suivants :

- `Microsoft.Agents.AI` (1.0.0-preview)
- `Microsoft.Agents.AI.Abstractions` (1.0.0-preview)
- `Microsoft.Extensions.Configuration.Json`
- `Microsoft.Extensions.Hosting`
- `Microsoft.Extensions.Http`

## Configuration

1. Ouvrez `appsettings.json`
2. Remplacez `"your-api-key-here"` par votre clé API OpenAI
3. Ajustez le modèle si nécessaire (par défaut : `gpt-4o-mini`)

## Exécution

```bash
dotnet run
```

L'application envoie une question codée en dur à l'agent, qui utilise le client LLM pour obtenir une réponse depuis OpenAI, puis affiche le résultat dans la console.

## Architecture

```
┌─────────────────┐     ┌─────────────┐     ┌──────────────────┐
│   Program.cs    │────▶│ MyBusiness  │────▶│  OpenAiLlmClient │
│  (DI & Config)  │     │    Agent    │     │                  │
└─────────────────┘     └─────────────┘     └──────────────────┘
                              │                      │
                              ▼                      ▼
                        ┌───────────┐          ┌──────────┐
                        │ ILlmClient│          │ OpenAI   │
                        │(Abstraction)         │   API    │
                        └───────────┘          └──────────┘
```

- **Program.cs** : Point d'entrée configurant l'injection de dépendances avec `Microsoft.Extensions.Hosting`
- **MyBusinessAgent** : Agent métier héritant de `AIAgent`, utilise uniquement l'abstraction `ILlmClient`
- **OpenAiLlmClient** : Implémentation concrète de `ILlmClient` qui appelle l'API OpenAI publique via `HttpClient`
- **ILlmClient** : Interface d'abstraction permettant de découpler l'agent de l'implémentation LLM

## Structure du projet

```
├── Program.cs              # Point d'entrée et configuration DI
├── MyBusinessAgent.cs      # Agent métier
├── OpenAiLlmClient.cs      # Client OpenAI
├── OpenAiOptions.cs        # Options de configuration
├── appsettings.json        # Configuration (clé API, modèle)
└── AgentFrameworkSample.csproj

