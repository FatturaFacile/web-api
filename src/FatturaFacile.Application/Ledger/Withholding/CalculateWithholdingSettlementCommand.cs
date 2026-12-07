// <copyright file="CalculateWithholdingSettlementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Calculates (or calculates again) the withholding settlement of a month (Laravel "WithholdingSettlementController@calculate").
/// </summary>
public sealed record CalculateWithholdingSettlementCommand : ICommand<WithholdingSettlementDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the year.
    /// </summary>
    public int? Year { get; init; }

    /// <summary>
    /// Gets the month (1 to 12).
    /// </summary>
    public int? Month { get; init; }
}
