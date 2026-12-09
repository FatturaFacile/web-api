// <copyright file="AiOrchestratorErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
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

    /// <summary>The prompt is empty.</summary>
    public const string PromptRequired = "ai_orch_prompt_required";

    /// <summary>A vision capability needs at least one image.</summary>
    public const string VisionInputRequired = "ai_orch_vision_input_required";

    /// <summary>An embedding call needs at least one text.</summary>
    public const string EmbeddingInputRequired = "ai_orch_embedding_input_required";

    /// <summary>The monthly budget is spent and no local model can take over (402).</summary>
    public const string BudgetExceeded = "ai_orch_budget_exceeded";

    /// <summary>The provider is temporarily unavailable (503).</summary>
    public const string ProviderUnavailable = "ai_orch_provider_unavailable";

    /// <summary>The provider refused the call or answered with something unusable (502).</summary>
    public const string ProviderFailed = "ai_orch_provider_failed";

    /// <summary>The provider did not answer with the embeddings asked for (502).</summary>
    public const string ProviderBadResponse = "ai_orch_provider_bad_response";

    /// <summary>The record type or identifier of a RAG entry is not valid.</summary>
    public const string RagEntityInvalid = "ai_orch_rag_entity_invalid";

    /// <summary>The permission of a RAG entry is not valid.</summary>
    public const string RagPermissionInvalid = "ai_orch_rag_permission_invalid";

    /// <summary>The record is cut into more chunks than allowed.</summary>
    public const string RagTooManyChunks = "ai_orch_rag_too_many_chunks";

    /// <summary>The provider returned an empty vector.</summary>
    public const string EmbeddingEmpty = "ai_orch_embedding_empty";

    /// <summary>The provider returned a vector longer than the store holds.</summary>
    public const string EmbeddingDimensionExceeded = "ai_orch_embedding_dimension_exceeded";

    /// <summary>Gets the refusal of an empty prompt.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Prompt() =>
        new(PromptRequired, "The prompt must not be empty.");

    /// <summary>Gets the refusal of a vision call without an image.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException VisionInput() =>
        new(VisionInputRequired, "This capability needs at least one image or PDF.");

    /// <summary>Gets the refusal of an embedding call without a text.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException EmbeddingInput() =>
        new(EmbeddingInputRequired, "At least one non-empty text to embed is required.");

    /// <summary>Gets the stop of a call by the spent monthly budget.</summary>
    /// <param name="spent">The amount spent this month.</param>
    /// <param name="cap">The monthly budget.</param>
    /// <param name="currency">The currency.</param>
    /// <returns>The exception.</returns>
    public static PaymentRequiredException Budget(string spent, string cap, string currency) =>
        new(BudgetExceeded, $"The monthly AI budget is spent ({spent} of {cap} {currency}).", Parameters(("spent", spent), ("cap", cap), ("currency", currency)));

    /// <summary>Gets the problem of a provider that is temporarily unavailable.</summary>
    /// <param name="provider">The provider.</param>
    /// <param name="reason">The reason.</param>
    /// <returns>The exception.</returns>
    public static ServiceUnavailableException Unavailable(string provider, string reason) =>
        new(ProviderUnavailable, $"The AI provider {provider} is temporarily unavailable ({reason}).", Parameters(("provider", provider), ("reason", reason)));

    /// <summary>Gets the problem of a provider that refused the call.</summary>
    /// <param name="provider">The provider.</param>
    /// <param name="reason">The reason.</param>
    /// <returns>The exception.</returns>
    public static UpstreamFailureException Failed(string provider, string reason) =>
        new(ProviderFailed, $"The AI provider {provider} failed ({reason}).", Parameters(("provider", provider), ("reason", reason)));

    /// <summary>Gets the problem of a provider that did not return the embeddings.</summary>
    /// <returns>The exception.</returns>
    public static UpstreamFailureException BadResponse() =>
        new(ProviderBadResponse, "The AI provider did not return the embeddings that were asked for.");

    /// <summary>Gets the refusal of an invalid record reference.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException RagEntity() =>
        new(RagEntityInvalid, "The record type must start with a letter (letters, digits, underscore, dot and hyphen) and the identifier must be at most 64 characters.");

    /// <summary>Gets the refusal of an invalid required permission.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException RagPermission() =>
        new(RagPermissionInvalid, "The required permission is not a valid permission key.");

    /// <summary>Gets the refusal of a record that is cut into too many chunks.</summary>
    /// <param name="maximum">The largest number of chunks.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException TooManyChunks(int maximum) =>
        new(RagTooManyChunks, $"The text is cut into more than {maximum.ToString(CultureInfo.InvariantCulture)} chunks.", Parameters(("maximum", maximum)));

    /// <summary>Gets the refusal of an empty vector.</summary>
    /// <returns>The exception.</returns>
    public static UpstreamFailureException EmptyEmbedding() =>
        new(EmbeddingEmpty, "The provider returned an empty embedding.");

    /// <summary>Gets the refusal of a vector that is too long.</summary>
    /// <param name="dimension">The length of the vector.</param>
    /// <param name="maximum">The longest vector the store holds.</param>
    /// <returns>The exception.</returns>
    public static UpstreamFailureException TooLongEmbedding(int dimension, int maximum) =>
        new(EmbeddingDimensionExceeded, $"The embedding has {dimension.ToString(CultureInfo.InvariantCulture)} dimensions; the store holds at most {maximum.ToString(CultureInfo.InvariantCulture)}.", Parameters(("dimension", dimension), ("maximum", maximum)));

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
