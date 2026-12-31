// <copyright file="CamtStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>The header of one statement, notification or report.</summary>
public sealed record CamtStatementDto
{
    /// <summary>Gets the position of the statement in the answer.</summary>
    public int Index { get; init; }

    /// <summary>Gets the name of the file; for an archive, "archive/entry".</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Gets the message: "camt.052", "camt.053" or "camt.054".</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the identifier given by the bank.</summary>
    public string? Id { get; init; }

    /// <summary>Gets the IBAN or account number, without spaces.</summary>
    public string Account { get; init; } = string.Empty;

    /// <summary>Gets the currency of the account.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the owner of the account.</summary>
    public string? Owner { get; init; }

    /// <summary>Gets the bank.</summary>
    public string? Bank { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly? To { get; init; }

    /// <summary>Gets the opening balance.</summary>
    public CamtBalanceDto? Opening { get; init; }

    /// <summary>Gets the closing balance.</summary>
    public CamtBalanceDto? Closing { get; init; }
}
