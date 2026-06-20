# Copilot Instructions

## Architecture Principles

- **Separation of concerns** — Each class/file must have a single, clear responsibility. Never mix infrastructure (I/O, APIs, platform calls) with business logic or configuration.
- **Reusable components first** — Before writing new code, extract anything that could be reused into its own class or module. Favor small, composable units over monolithic implementations.
- **Layered design** — Keep distinct layers (e.g., entry point, engine/logic, platform/infrastructure, configuration). Dependencies flow inward: outer layers depend on inner ones, never the reverse.
- **Interfaces for extensibility** — When a component has an alternative implementation or could be swapped (e.g., input backends, config sources), define an interface or abstract class.

## Project Organization

- **Solution at root, projects in subfolders** — The `.slnx` file lives at the repo root. Each project gets its own subfolder (e.g., `AutoClicker/AutoClicker.csproj`). This keeps the root clean and ready for multi-project solutions.
- **Organize source files by type** — Group files into folders that reflect what they are: `Models/`, `Interfaces/`, `Services/`, `Enums/`, `Infrastructure/`, etc. Each file's namespace must match its location in the project (e.g., a file at `Models/AppConfigModel.cs` uses namespace `ProjectName.Models`).
- **Naming suffixes** — Models must end with `Model` (e.g., `AppConfigModel`, `ResolvedKeyModel`). Services must end with `Service` (e.g., `ConfigLoaderService`, `KeyResolverService`). File names must match the class name.
- Non-functional files (`.gitignore`, `README.md`, solution files) should be grouped into a **solution folder** in the Visual Studio solution to keep the project explorer focused on code.

## Code Style

- One concern per file. If a file has two unrelated classes, split them.
- Keep methods short and focused. If a method does two things, extract one.
- Prefer composition over inheritance.
- No magic values — use constants, enums, or configuration.
- **Centralize user-facing text** — Store all messages, labels, and error strings in a dedicated `Constants/Messages` class. Never hardcode text inline.
- Name things for what they do, not how they're implemented.
- **Legibility over cleverness** — avoid tuple swaps, dense ternaries, bitwise tricks, or any one-liner that requires "stopping to think". If a simpler, more verbose version is easier to read, use it.

## Reusability Checklist

When writing or modifying code, ask:

1. Could this logic be used in another project? → Extract to a standalone class or library.
2. Is this coupled to a specific platform or framework? → Isolate behind an abstraction.
3. Does this duplicate something that already exists? → Reuse the existing component.
