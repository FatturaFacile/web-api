// <copyright file="RunbookStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A remediation step.</summary>
/// <param name="Title">What to do.</param>
/// <param name="Detail">How to do it.</param>
public sealed record RunbookStepDto(string? Title, string? Detail);
