// <copyright file="UpdateVatTaxSettingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettings;

/// <summary>
/// Changes the VAT settings of the tenant: only the fields that are present are changed (Laravel "UpdateVatTaxSettingRequest").
/// </summary>
public sealed record UpdateVatTaxSettingCommand : ICommand<VatTaxSettingDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the settlement periodicity.
    /// </summary>
    public Optional<string?> Periodicity { get; init; }

    /// <summary>
    /// Gets the VAT regime.
    /// </summary>
    public Optional<string?> Regime { get; init; }

    /// <summary>
    /// Gets the first flat-rate percentage.
    /// </summary>
    public Optional<decimal?> SssRate1 { get; init; }

    /// <summary>
    /// Gets the second flat-rate percentage.
    /// </summary>
    public Optional<decimal?> SssRate2 { get; init; }

    /// <summary>
    /// Gets the flat tax rates, a JSON array or object of numbers.
    /// </summary>
    public Optional<JsonElement?> FlatTaxRates { get; init; }

    /// <summary>
    /// Gets the account of the flat-rate adjustment.
    /// </summary>
    public Optional<Guid?> FlatRateAdjustmentAccountId { get; init; }

    /// <summary>
    /// Gets the account of the acquisition tax.
    /// </summary>
    public Optional<Guid?> AcquisitionTaxAccountId { get; init; }

    /// <summary>
    /// Gets the output VAT account identifiers.
    /// </summary>
    public Optional<IReadOnlyList<string>?> OutputVatAccountIds { get; init; }

    /// <summary>
    /// Gets the input VAT account identifiers.
    /// </summary>
    public Optional<IReadOnlyList<string>?> InputVatAccountIds { get; init; }

    /// <summary>
    /// Gets the VAT settlement account.
    /// </summary>
    public Optional<Guid?> SettlementAccountId { get; init; }

    /// <summary>
    /// Gets the interest expense account.
    /// </summary>
    public Optional<Guid?> InterestExpenseAccountId { get; init; }

    /// <summary>
    /// Gets the tax code of the declarant.
    /// </summary>
    public Optional<string?> DeclarantTaxCode { get; init; }

    /// <summary>
    /// Gets the role code of the declarant.
    /// </summary>
    public Optional<string?> DeclarantRoleCode { get; init; }

    /// <summary>
    /// Gets whether a settlement below the minimum is carried over.
    /// </summary>
    public Optional<bool?> CarryOverBelowMinimum { get; init; }

    /// <summary>
    /// Gets the Swiss VAT basis.
    /// </summary>
    public Optional<string?> MwstBasis { get; init; }

    /// <summary>
    /// Gets the pro-rata percentage of the periodic liquidations.
    /// </summary>
    public Optional<decimal?> LipeProrataPercent { get; init; }

    /// <summary>
    /// Gets the advance of the periodic liquidations.
    /// </summary>
    public Optional<decimal?> LipeAdvanceAmount { get; init; }
}
