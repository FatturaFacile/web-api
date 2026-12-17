// <copyright file="AuditChecklistLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>A requirement sent with a new audit.</summary>
/// <param name="Clause">The clause.</param>
/// <param name="Requirement">The requirement.</param>
public sealed record AuditChecklistLine(string? Clause, string? Requirement);
