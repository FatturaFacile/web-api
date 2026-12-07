// <copyright file="AddGoodwillImpairmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Records an impairment of the goodwill of an acquisition (Laravel "ConsolidationInputController@storeImpairment").
/// </summary>
/// <param name="AcquisitionId">The acquisition.</param>
public sealed record AddGoodwillImpairmentCommand(Guid AcquisitionId) : ICommand<ConsolidationAcquisitionDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the fiscal year, from 1900 to 2200.
    /// </summary>
    public int? FiscalYear { get; init; }

    /// <summary>
    /// Gets the amount written off, above 0 with at most four decimals.
    /// </summary>
    public decimal? Amount { get; init; }
}
