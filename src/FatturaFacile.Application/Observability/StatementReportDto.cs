// <copyright file="StatementReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The statement statistics of the database, or why they are not available.</summary>
/// <param name="Available">Whether statistics could be read.</param>
/// <param name="Reason">The reason code otherwise.</param>
/// <param name="Hint">What to do about it.</param>
/// <param name="Statements">The statements.</param>
public sealed record StatementReportDto(bool Available, string? Reason, string? Hint, IReadOnlyList<StatementDto> Statements);
