// <copyright file="CurrencySetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Settings;

/// <summary>
/// The currency settings of a company ("currency_settings", Laravel "CurrencySetting"): the active currencies, the threshold of the
/// daily movement alert, the treatment of the unrealised gains, the VAT rate method and the optional revaluation accounts.
/// </summary>
public sealed class CurrencySetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the active currencies, upper case and sorted.</summary>
    public IReadOnlyList<string> ActiveCurrencies { get; set; } = [];

    /// <summary>Gets or sets the threshold of the daily movement alert, in percent.</summary>
    public decimal? AlertThresholdPercent { get; set; }

    /// <summary>Gets or sets the treatment of the unrealised gains, one of <see cref="UnrealisedGainTreatments"/>.</summary>
    public string UnrealizedGainTreatment { get; set; } = UnrealisedGainTreatments.Recognise;

    /// <summary>Gets or sets the VAT rate method, one of <see cref="CurrencyVatRateMethods"/>.</summary>
    public string VatRateMethod { get; set; } = CurrencyVatRateMethods.Ecb;

    /// <summary>Gets or sets when the VAT rate method changed.</summary>
    public DateTime? VatMethodChangedAt { get; set; }

    /// <summary>Gets or sets the account of the unrealised gains.</summary>
    public Guid? UnrealizedGainAccountId { get; set; }

    /// <summary>Gets or sets the account of the unrealised losses.</summary>
    public Guid? UnrealizedLossAccountId { get; set; }

    /// <summary>Gets or sets the account that holds the unrealised gains kept back.</summary>
    public Guid? UnrealizedGainProvisionAccountId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
