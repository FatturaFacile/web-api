// <copyright file="AiTokenLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// One row of the append-only consumption ledger (table "ai_token_ledgers"): one model call, with the price list applied. It holds
/// token counts and costs, never prompts or personal data.
/// </summary>
public sealed class AiTokenLedger : IEntity, ITenantEntity
{
    private AiTokenLedger()
    {
        FeatureCode = FeatureCodes.Copilot;
        Provider = string.Empty;
        ModelName = string.Empty;
        RegionCode = string.Empty;
        Currency = "CHF";
        BillingPeriod = string.Empty;
    }

    /// <inheritdoc/>
    public Guid Id { get; private set; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the user of the call.</summary>
    public Guid? UserId { get; private set; }

    /// <summary>Gets the department of the call.</summary>
    public Guid? DepartmentId { get; private set; }

    /// <summary>Gets the register record of the call.</summary>
    public Guid? AuditLogId { get; private set; }

    /// <summary>Gets the feature of the call.</summary>
    public string FeatureCode { get; private set; }

    /// <summary>Gets the provider of the call.</summary>
    public string Provider { get; private set; }

    /// <summary>Gets the model of the call.</summary>
    public string ModelName { get; private set; }

    /// <summary>Gets the region of the call.</summary>
    public string RegionCode { get; private set; }

    /// <summary>Gets the input tokens.</summary>
    public long InputTokens { get; private set; }

    /// <summary>Gets the output tokens.</summary>
    public long OutputTokens { get; private set; }

    /// <summary>Gets the input and output tokens.</summary>
    public long TotalTokens { get; private set; }

    /// <summary>Gets the price of 1000 input tokens.</summary>
    public decimal UnitInputCost { get; private set; }

    /// <summary>Gets the price of 1000 output tokens.</summary>
    public decimal UnitOutputCost { get; private set; }

    /// <summary>Gets the estimated cost of the call.</summary>
    public decimal EstimatedCost { get; private set; }

    /// <summary>Gets the currency of the costs.</summary>
    public string Currency { get; private set; }

    /// <summary>Gets the billing period, "yyyy-MM".</summary>
    public string BillingPeriod { get; private set; }

    /// <summary>Gets the time of the call.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Creates a ledger row.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="entry">What the gateway reports.</param>
    /// <returns>The row, with the cost computed.</returns>
    public static AiTokenLedger Create(Guid? tenantId, AiTokenLedgerEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        AiGovernanceGuard.Required(entry.FeatureCode, nameof(entry.FeatureCode), nameof(entry));
        AiGovernanceGuard.Required(entry.Provider, nameof(entry.Provider), nameof(entry));
        AiGovernanceGuard.Required(entry.ModelName, nameof(entry.ModelName), nameof(entry));
        AiGovernanceGuard.Required(entry.Currency, nameof(entry.Currency), nameof(entry));
        AiGovernanceGuard.NotNegative(entry.InputTokens, nameof(entry.InputTokens), nameof(entry));
        AiGovernanceGuard.NotNegative(entry.OutputTokens, nameof(entry.OutputTokens), nameof(entry));
        return new AiTokenLedger
        {
            Id = Guid.CreateVersion7(),
            TenantId = tenantId,
            UserId = entry.UserId,
            DepartmentId = entry.DepartmentId,
            AuditLogId = entry.AuditLogId,
            FeatureCode = entry.FeatureCode,
            Provider = entry.Provider,
            ModelName = entry.ModelName,
            RegionCode = entry.RegionCode,
            InputTokens = entry.InputTokens,
            OutputTokens = entry.OutputTokens,
            TotalTokens = entry.InputTokens + entry.OutputTokens,
            UnitInputCost = entry.UnitInputCost,
            UnitOutputCost = entry.UnitOutputCost,
            EstimatedCost = Math.Round((entry.InputTokens / 1000m * entry.UnitInputCost) + (entry.OutputTokens / 1000m * entry.UnitOutputCost), 6, MidpointRounding.AwayFromZero),
            Currency = entry.Currency.ToUpperInvariant(),
            BillingPeriod = entry.At.ToString("yyyy-MM", CultureInfo.InvariantCulture),
            CreatedAt = entry.At,
        };
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Gives the row an identifier when it has none.</summary>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
