// <copyright file="UpdateCurrencySettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Settings;

/// <summary>Saves the currency settings of the company.</summary>
public sealed record UpdateCurrencySettingsCommand : ICommand<CurrencySettingsDto>, ITransactionalRequest
{
    /// <summary>Gets the active currencies; the functional currency is always added.</summary>
    public IReadOnlyList<string>? ActiveCurrencies { get; init; }

    /// <summary>Gets the threshold of the daily movement alert, in percent.</summary>
    public decimal? AlertThresholdPercent { get; init; }

    /// <summary>Gets the treatment of the unrealised gains.</summary>
    public string? UnrealizedGainTreatment { get; init; }

    /// <summary>Gets the VAT rate method; the current one when omitted.</summary>
    public string? VatRateMethod { get; init; }

    /// <summary>Gets the account of the unrealised gains.</summary>
    public Guid? UnrealizedGainAccountId { get; init; }

    /// <summary>Gets the account of the unrealised losses.</summary>
    public Guid? UnrealizedLossAccountId { get; init; }

    /// <summary>Gets the account that holds the unrealised gains kept back.</summary>
    public Guid? UnrealizedGainProvisionAccountId { get; init; }
}
