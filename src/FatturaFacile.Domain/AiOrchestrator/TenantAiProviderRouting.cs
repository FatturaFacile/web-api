// <copyright file="TenantAiProviderRouting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiOrchestrator;

/// <summary>
/// How one task capability of a company is routed: primary and fallback provider and model, endpoint, API key, data residency, PII
/// scrubbing and monthly budget (table "tenant_ai_provider_routings"). The keys are stored protected by the application layer and are
/// never returned.
/// </summary>
public sealed class TenantAiProviderRouting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest model identifier.</summary>
    public const int ModelMaxLength = 160;

    /// <summary>Longest endpoint.</summary>
    public const int EndpointMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="TenantAiProviderRouting"/> class.
    /// </summary>
    /// <param name="taskCapability">The capability, one of <see cref="TaskCapabilities"/>.</param>
    /// <param name="primaryProvider">The primary provider, one of <see cref="OrchestratorProviders"/>.</param>
    /// <param name="modelIdentifier">The model of the primary provider.</param>
    public TenantAiProviderRouting(string taskCapability, string primaryProvider, string modelIdentifier)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(taskCapability);
        ArgumentException.ThrowIfNullOrWhiteSpace(primaryProvider);
        ArgumentException.ThrowIfNullOrWhiteSpace(modelIdentifier);
        TaskCapability = taskCapability;
        PrimaryProvider = primaryProvider;
        ModelIdentifier = modelIdentifier;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the capability, unique for a company.</summary>
    public string TaskCapability { get; }

    /// <summary>Gets or sets the primary provider.</summary>
    public string PrimaryProvider { get; set; }

    /// <summary>Gets or sets the model of the primary provider.</summary>
    public string ModelIdentifier { get; set; }

    /// <summary>Gets or sets the endpoint of the primary provider; <see langword="null"/> for the public host of the vendor.</summary>
    public string? EndpointBaseUrl { get; set; }

    /// <summary>Gets or sets the protected API key of the primary provider.</summary>
    public string? EncryptedApiKey { get; set; }

    /// <summary>Gets or sets the fallback provider.</summary>
    public string? FallbackProvider { get; set; }

    /// <summary>Gets or sets the model of the fallback provider.</summary>
    public string? FallbackModelIdentifier { get; set; }

    /// <summary>Gets or sets the endpoint of the fallback provider.</summary>
    public string? FallbackEndpointBaseUrl { get; set; }

    /// <summary>Gets or sets the protected API key of the fallback provider.</summary>
    public string? FallbackEncryptedApiKey { get; set; }

    /// <summary>Gets or sets the data residency mode.</summary>
    public string DataResidencyMode { get; set; } = DataResidencyModes.CloudAllowed;

    /// <summary>Gets or sets a value indicating whether personal data is scrubbed before a call to a hosted provider.</summary>
    public bool EnablePiiScrubbingBeforeCloudCall { get; set; } = true;

    /// <summary>Gets or sets the monthly budget; <see langword="null"/> for none.</summary>
    public decimal? MonthlyTokenBudgetCapAmount { get; set; }

    /// <summary>Gets or sets the currency of the budget.</summary>
    public string BudgetCurrency { get; set; } = BudgetCurrencies.Chf;

    /// <summary>Gets or sets a value indicating whether a spent budget degrades the capability to a local model.</summary>
    public bool DegradeToLocalOnBudgetExceeded { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the policy routes calls.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets a value indicating whether the primary provider has a key.</summary>
    public bool HasApiKey => !string.IsNullOrEmpty(EncryptedApiKey);

    /// <summary>Gets a value indicating whether the fallback provider has a key.</summary>
    public bool HasFallbackApiKey => !string.IsNullOrEmpty(FallbackEncryptedApiKey);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
