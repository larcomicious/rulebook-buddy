# Rulebook Buddy

An AI-assisted companion for board game rulebooks. Upload a rulebook, ask questions about its rules, and receive answers grounded in relevant sections of the document.

**Project Status:** In Development  
**Project Type:** Personal Project  
**Platform:** Local Web API

## Overview

Rulebook Buddy is a project inspired by playing board games with friends and frequently referring back to their rulebooks. Instead of manually searching through pages to clarify a rule, players can ask questions in natural language and retrieve relevant information from an uploaded rulebook.

The application uses document processing, vector embeddings, semantic search, and a locally hosted language model to retrieve relevant passages and generate answers with page-level references.

## Features

- **PDF Upload and Validation:** Upload board game rulebooks with file validation and size restrictions.
- **Text Extraction and Chunking:** Extract text from PDFs and divide it into smaller, overlapping sections for retrieval.
- **Vector Embeddings:** Generate text embeddings using a locally hosted embedding model.
- **Semantic Search:** Retrieve relevant rulebook passages using vector similarity search.
- **Question Answering:** Generate natural-language answers using a locally hosted language model.
- **Source References:** Include relevant page numbers alongside generated answers.

## Technology Stack

| Component | Technology |
|---|---|
| Backend | ASP.NET Core Web API (.NET 10) |
| Database | PostgreSQL |
| Vector Search | pgvector |
| ORM | Entity Framework Core |
| Embeddings | Ollama, nomic-embed-text |
| Language Model | Ollama, qwen2.5:3b |
| API Documentation | Swagger / OpenAPI |

## How It Works

1. A user uploads a board game rulebook in PDF format.
2. The API validates the file, extracts its text, and divides the content into chunks.
3. Ollama generates vector embeddings for the extracted chunks.
4. The embeddings and associated document information are stored in PostgreSQL using pgvector.
5. When a user submits a question, the application generates an embedding for the query and retrieves semantically relevant chunks.
6. The retrieved context is passed to the language model to generate an answer, accompanied by source page references.

## Local Development

### Prerequisites

- .NET 10 SDK
- Docker Desktop with Docker Compose
- Ollama

### Models

Pull the models used by the application:

```bash
ollama pull nomic-embed-text
ollama pull qwen2.5:3b
```

Make sure Ollama is running and available at `http://localhost:11434`.

### Running the Application

1. Clone the repository.
2. Start the PostgreSQL database using the repository's Docker Compose configuration.
3. Restore the .NET dependencies.
4. Run the ASP.NET Core API.
5. Open the Swagger UI address provided by the application.

Database connection settings and other local configuration must be set up before running the API. Refer to the project's configuration files and development notes.

## Development Notes

This project is currently a locally running prototype. Model inference and embedding generation are handled through Ollama, while PostgreSQL and pgvector provide persistent storage and semantic retrieval.

Uploaded rulebooks are stored locally and are not included in the repository. The application is still under development, and generated answers should be checked against their cited rulebook pages.

## Future Improvements

- Improve retrieval accuracy and handling of ambiguous questions.
- Expand testing across different board game rulebooks.
- Improve answer grounding and source attribution.
- Develop a user-facing frontend.
- Explore deployment options for making the application accessible to other players.
