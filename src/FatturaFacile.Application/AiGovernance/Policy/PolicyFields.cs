// <copyright file="PolicyFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiGovernance;

namespace FatturaFacile.Application.AiGovernance.Policy;

/// <summary>
/// The fields of the AI policy (Laravel "UpdatePolicyRequest"). A field that is absent stays unchanged.
/// </summary>
public sealed record PolicyFields
{
    /// <summary>Gets a value indicating whether the AI processing is switched on.</summary>
    public Optional<bool?> IsAiEnabled { get; init; }

    /// <summary>Gets the redaction mode, see <see cref="RedactionModes"/>.</summary>
    public Optional<string?> DefaultRedactionMode { get; init; }

    /// <summary>Gets how long a redacted value stays in the vault, 30 to 3600 seconds.</summary>
    public Optional<int?> VaultTtlSeconds { get; init; }

    /// <summary>Gets a value indicating whether a result that changes accounting data needs a review.</summary>
    public Optional<bool?> RequireHitlForAccounting { get; init; }

    /// <summary>Gets a value indicating whether a result that changes tax data needs a review.</summary>
    public Optional<bool?> RequireHitlForTax { get; init; }

    /// <summary>Gets a value indicating whether a result that changes HR data needs a review.</summary>
    public Optional<bool?> RequireHitlForHr { get; init; }

    /// <summary>Gets a value indicating whether providers must not retain the data.</summary>
    public Optional<bool?> ZeroDataRetentionEnforced { get; init; }

    /// <summary>Gets the regions the company allows: CH, EU or GLOBAL, at least one.</summary>
    public Optional<IReadOnlyList<string>?> AllowedRegions { get; init; }

    /// <summary>Gets the rules of the detectors by kind of personal data, as the JSON the request carried.</summary>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> PiiEntityRules { get; init; }

    /// <summary>Applies the fields that were sent to a policy.</summary>
    /// <param name="policy">The policy.</param>
    public void ApplyTo(TenantAiPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);
        policy.IsAiEnabled = IsAiEnabled.Value ?? policy.IsAiEnabled;
        policy.DefaultRedactionMode = DefaultRedactionMode.Value ?? policy.DefaultRedactionMode;
        policy.VaultTtlSeconds = VaultTtlSeconds.Value ?? policy.VaultTtlSeconds;
        policy.RequireHitlForAccounting = RequireHitlForAccounting.Value ?? policy.RequireHitlForAccounting;
        policy.RequireHitlForTax = RequireHitlForTax.Value ?? policy.RequireHitlForTax;
        policy.RequireHitlForHr = RequireHitlForHr.Value ?? policy.RequireHitlForHr;
        policy.ZeroDataRetentionEnforced = ZeroDataRetentionEnforced.Value ?? policy.ZeroDataRetentionEnforced;
        policy.AllowedRegions = AllowedRegions.Value ?? policy.AllowedRegions;
        if (PiiEntityRules.Value is { } rules)
        {
            policy.PiiEntityRulesJson = PolicyRules.Normalise(rules);
        }
    }
}
