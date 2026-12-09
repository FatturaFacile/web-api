// <copyright file="RoutingPolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Policies;

/// <summary>
/// The routing policy of a task capability (Laravel "RoutingPolicyResource"). The API keys are never part of it.
/// </summary>
/// <param name="Id">The policy.</param>
/// <param name="TaskCapability">The capability.</param>
/// <param name="PrimaryProvider">The primary provider.</param>
/// <param name="ModelIdentifier">The model of the primary provider.</param>
/// <param name="EndpointBaseUrl">The endpoint of the primary provider.</param>
/// <param name="HasApiKey">Whether the primary provider has a key.</param>
/// <param name="ApiKeyLast4">The last four characters of the key.</param>
/// <param name="FallbackProvider">The fallback provider.</param>
/// <param name="FallbackModelIdentifier">The model of the fallback provider.</param>
/// <param name="FallbackEndpointBaseUrl">The endpoint of the fallback provider.</param>
/// <param name="HasFallbackApiKey">Whether the fallback provider has a key.</param>
/// <param name="DataResidencyMode">The data residency mode.</param>
/// <param name="EnablePiiScrubbingBeforeCloudCall">Whether personal data is scrubbed before a call to a hosted provider.</param>
/// <param name="MonthlyTokenBudgetCapAmount">The monthly budget, with two decimals.</param>
/// <param name="BudgetCurrency">The currency of the budget.</param>
/// <param name="DegradeToLocalOnBudgetExceeded">Whether a spent budget degrades the capability to a local model.</param>
/// <param name="IsActive">Whether the policy routes calls.</param>
/// <param name="UpdatedAt">When the policy last changed.</param>
public sealed record RoutingPolicyDto(
    Guid Id,
    string TaskCapability,
    string PrimaryProvider,
    string ModelIdentifier,
    string? EndpointBaseUrl,
    bool HasApiKey,
    string? ApiKeyLast4,
    string? FallbackProvider,
    string? FallbackModelIdentifier,
    string? FallbackEndpointBaseUrl,
    bool HasFallbackApiKey,
    string DataResidencyMode,
    bool EnablePiiScrubbingBeforeCloudCall,
    string? MonthlyTokenBudgetCapAmount,
    string BudgetCurrency,
    bool DegradeToLocalOnBudgetExceeded,
    bool IsActive,
    DateTime? UpdatedAt);
