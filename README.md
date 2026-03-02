
# Wisej.AI.SmartMermaidAdapter

Welcome to the Wisej.AI.SmartMermaidAdapter project! This library adds AI-powered Mermaid diagram generation to your Wisej.NET applications by extending the Wisej Mermaid control with Smart Adapter capabilities.

## Features

- **AI-Driven Mermaid Diagram Generation**
  - Converts user-provided text into Mermaid diagrams using Wisej.AI sessions and prompts.

- **Automatic Diagram Validation**
  - Validates generated Mermaid source before applying it to the control.

- **Auto-Run on Input Changes**
  - Supports automatic execution when the Mermaid control text changes.

- **Configurable Retry Logic**
  - Includes a `MaxIterations` setting to limit retries when diagram validation fails.

- **Error Event Integration**
  - Raises an `Error` event with validation details when generation cannot produce a valid diagram.

- **Prompt-Based Behavior**
  - Uses an embedded prompt (`AI/Prompts.ini`) to enforce Mermaid-only output from the model.

## Requirements

- Wisej.NET 4.x
- Wisej.AI 4.x
- Wisej Mermaid extension (`Wisej-4-Mermaid`)
- Access to Wisej.AI services as a Wisej technology partner
