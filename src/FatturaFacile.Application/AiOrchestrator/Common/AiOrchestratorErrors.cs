// <copyright file="AiOrchestratorErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AiOrchestrator.Common;

/// <summary>
/// The problems of the AI orchestrator. The Laravel "AiOrchestratorException" carries a code and a status (422 unless stated): the
/// residency violation is a 403, a missing policy a 404. The codes are translated under "problems.{code}".
/// </summary>
public static class AiOrchestratorErrors
{
    /// <summary>The data residency mode does not allow the provider (403).</summary>
    public const string ResidencyBlocked = "ai_orch_residency_blocked";

    /// <summary>The mode cannot be applied because capabilities still use a provider it does not allow.</summary>
    public const string ResidencyConflicts = "ai_orch_residency_conflicts";

    /// <summary>The monthly budget is not a positive amount with at most two decimals.</summary>
    public const string BudgetCapInvalid = "ai_orch_budget_cap_invalid";

    /// <summary>The provider cannot serve the capability.</summary>
    public const string CapabilityNotSupported = "ai_orch_capability_not_supported";

    /// <summary>A hosted provider needs an API key.</summary>
    public const string ApiKeyRequired = "ai_orch_api_key_required";

    /// <summary>The endpoint is not a safe URL.</summary>
    public const string EndpointInvalid = "ai_orch_endpoint_invalid";

    /// <summary>The fallback is the same route as the primary.</summary>
    public const string FallbackSameAsPrimary = "ai_orch_fallback_same_as_primary";

    /// <summary>No policy is configured for the capability (404).</summary>
    public const string RoutingPolicyMissing = "ai_orch_routing_policy_missing";

    /// <summary>Gets the refusal of a provider by the residency mode.</summary>
    /// <param name="provider">The provider.</param>
    /// <param name="mode">The mode.</param>
    /// <returns>The exception.</returns>
    public static ForbiddenAccessException Residency(string provider, string mode) =>
        new(ResidencyBlocked, $"The data residency mode {mode} does not allow the provider {provider}.", Parameters(("provider", provider), ("mode", mode)));

    /// <summary>Gets the refusal of a mode that existing policies break.</summary>
    /// <param name="mode">The mode.</param>
    /// <param name="capabilities">The capabilities in conflict, comma separated.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Conflicts(string mode, string capabilities) =>
        new(ResidencyConflicts, $"The mode {mode} cannot be applied: these capabilities still use a provider it does not allow: {capabilities}.", Parameters(("mode", mode), ("capabilities", capabilities)));

    /// <summary>Gets the refusal of an invalid budget.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException BudgetCap() =>
        new(BudgetCapInvalid, "The monthly budget must be a positive amount with at most two decimals.");

    /// <summary>Gets the refusal of a provider that cannot serve a capability.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="provider">The provider.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException NotSupported(string capability, string provider) =>
        new(CapabilityNotSupported, $"The provider {provider} cannot serve the capability {capability}.", Parameters(("capability", capability), ("provider", provider)));

    /// <summary>Gets the refusal of a hosted provider without a key.</summary>
    /// <param name="provider">The provider.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException KeyRequired(string provider) =>
        new(ApiKeyRequired, $"The provider {provider} needs an API key.", Parameters(("provider", provider)));

    /// <summary>Gets the refusal of an unsafe endpoint.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Endpoint() =>
        new(EndpointInvalid, "The endpoint URL is not valid: use http(s), no credentials in the URL, and https for a cloud provider.");

    /// <summary>Gets the refusal of a fallback equal to the primary.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException SameAsPrimary() =>
        new(FallbackSameAsPrimary, "The fallback must differ from the primary provider, model or endpoint.");

    /// <summary>Gets the problem of a capability without a policy.</summary>
    /// <param name="capability">The capability.</param>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException PolicyMissing(string capability) =>
        new(RoutingPolicyMissing, $"No active AI routing policy is configured for {capability}.", Parameters(("capability", capability)));

    private static Dictionary<string, object?> Parameters(params (string Key, object? Value)[] pairs)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var (key, value) in pairs)
        {
            parameters[key] = value;
        }

        return parameters;
    }
}
