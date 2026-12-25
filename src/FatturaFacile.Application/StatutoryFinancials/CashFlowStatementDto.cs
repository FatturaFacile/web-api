// <copyright file="CashFlowStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A generated cash flow statement.</summary>
public sealed record CashFlowStatementDto
{
    /// <summary>Gets the method.</summary>
    public string Method { get; init; } = string.Empty;

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<StatutoryLineDto> Lines { get; init; } = [];

    /// <summary>Gets the cash at the start of the year.</summary>
    public string OpeningCash { get; init; } = "0.0000";

    /// <summary>Gets the cash at the end of the year.</summary>
    public string ClosingCash { get; init; } = "0.0000";

    /// <summary>Gets the cash of the balance sheet.</summary>
    public string BalanceSheetCash { get; init; } = "0.0000";

    /// <summary>Gets the change the classification did not explain.</summary>
    public string Unexplained { get; init; } = "0.0000";

    /// <summary>Gets a value indicating whether the closing cash equals the balance sheet.</summary>
    public bool Reconciled { get; init; }

    /// <summary>Gets the rounding difference.</summary>
    public string Residual { get; init; } = "0.0000";

    /// <summary>Gets "OIC 10" or "FER 4".</summary>
    public string StandardLabel { get; init; } = string.Empty;
}
