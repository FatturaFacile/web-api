// <copyright file="IncomeStatementStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A generated income statement.</summary>
public sealed record IncomeStatementStatementDto
{
    /// <summary>Gets the method.</summary>
    public string Method { get; init; } = string.Empty;

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<StatutoryLineDto> Lines { get; init; } = [];

    /// <summary>Gets the net result.</summary>
    public string NetResult { get; init; } = "0.0000";
}
