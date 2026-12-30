// <copyright file="RunbookDiagnosticDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A diagnostic check.</summary>
/// <param name="Label">What it checks.</param>
/// <param name="Command">The command to run.</param>
public sealed record RunbookDiagnosticDto(string? Label, string? Command);
