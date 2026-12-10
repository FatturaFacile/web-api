// <copyright file="AiTokenLedgerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// What the AI gateway reports about the consumption of one model call, to be written to the ledger.
/// </summary>
public sealed record AiTokenLedgerEntry
{
    /// <summary>Gets the feature, see <see cref="FeatureCodes"/>.</summary>
    public string FeatureCode { get; init; } = FeatureCodes.Copilot;

    /// <summary>Gets the provider of the call.</summary>
    public string Provider { get; init; } = string.Empty;

    /// <summary>Gets the model of the call.</summary>
    public string ModelName { get; init; } = string.Empty;

    /// <summary>Gets the region of the call.</summary>
    public string RegionCode { get; init; } = string.Empty;

    /// <summary>Gets the input tokens.</summary>
    public long InputTokens { get; init; }

    /// <summary>Gets the output tokens.</summary>
    public long OutputTokens { get; init; }

    /// <summary>Gets the price of 1000 input tokens.</summary>
    public decimal UnitInputCost { get; init; }

    /// <summary>Gets the price of 1000 output tokens.</summary>
    public decimal UnitOutputCost { get; init; }

    /// <summary>Gets the currency of the prices.</summary>
    public string Currency { get; init; } = "CHF";

    /// <summary>Gets the time of the call.</summary>
    public DateTime At { get; init; }

    /// <summary>Gets the user of the call.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the department of the call.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the register record of the call.</summary>
    public Guid? AuditLogId { get; init; }
}
