// <copyright file="CurrencyFxRevaluationLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A line of a revaluation ("currency_fx_revaluation_lines", Laravel "CurrencyFxRevaluationLine"): one currency position with its
/// balance in the currency, its book value, the closing rate and the difference.
/// </summary>
public sealed class CurrencyFxRevaluationLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the revaluation.</summary>
    public Guid RevaluationId { get; set; }

    /// <summary>Gets or sets what the line values, one of <see cref="CurrencyRevaluationLineTypes"/>.</summary>
    public string LineType { get; set; } = string.Empty;

    /// <summary>Gets or sets the foreign currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the code of the control account, the IBAN or the code of the register.</summary>
    public string? Reference { get; set; }

    /// <summary>Gets or sets the ledger account the difference is posted on.</summary>
    public Guid? AccountId { get; set; }

    /// <summary>Gets or sets the balance in the currency; a payable is negative.</summary>
    public decimal CurrencyBalance { get; set; }

    /// <summary>Gets or sets the book value in the functional currency.</summary>
    public decimal BookValue { get; set; }

    /// <summary>Gets or sets the closing rate.</summary>
    public decimal ClosingRate { get; set; }

    /// <summary>Gets or sets the value at the closing rate.</summary>
    public decimal RevaluedValue { get; set; }

    /// <summary>Gets or sets the revalued value minus the book value.</summary>
    public decimal Difference { get; set; }

    /// <summary>Gets or sets the outcome, one of <see cref="CurrencyFxResults"/>.</summary>
    public string Result { get; set; } = CurrencyFxResults.Neutral;

    /// <summary>Gets or sets the treatment, one of <see cref="UnrealisedGainTreatments"/>.</summary>
    public string Treatment { get; set; } = UnrealisedGainTreatments.Recognise;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
