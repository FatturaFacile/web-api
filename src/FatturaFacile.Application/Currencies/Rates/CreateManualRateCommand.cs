// <copyright file="CreateManualRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>Records a rate of the company; a different value for the same day supersedes the previous version.</summary>
public sealed record CreateManualRateCommand : ICommand<ExchangeRateDto>, ITransactionalRequest
{
    /// <summary>Gets the source currency.</summary>
    public string? Base { get; init; }

    /// <summary>Gets the target currency.</summary>
    public string? Quote { get; init; }

    /// <summary>Gets the rate.</summary>
    public decimal? Rate { get; init; }

    /// <summary>Gets the day.</summary>
    public DateOnly? ValidOn { get; init; }

    /// <summary>Gets the kind, "mid" when omitted.</summary>
    public string? RateType { get; init; }

    /// <summary>Gets the reason, required for a contract rate.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the contract.</summary>
    public string? ContractReference { get; init; }
}
