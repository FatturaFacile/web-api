// <copyright file="CashFlowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The consolidated cash flow statement, indirect method.</summary>
public sealed record CashFlowDto
{
    /// <summary>Gets a value indicating whether opening balances exist.</summary>
    public bool Available { get; init; }

    /// <summary>Gets why it is not available.</summary>
    public string? ReasonKey { get; init; }

    /// <summary>Gets the rows.</summary>
    public IReadOnlyList<StatementRowDto> Rows { get; init; } = [];

    /// <summary>Gets the cash at the beginning.</summary>
    public string OpeningCash { get; init; } = string.Empty;

    /// <summary>Gets the cash at the end.</summary>
    public string ClosingCash { get; init; } = string.Empty;

    /// <summary>Gets the change of the cash.</summary>
    public string NetChange { get; init; } = string.Empty;
}
