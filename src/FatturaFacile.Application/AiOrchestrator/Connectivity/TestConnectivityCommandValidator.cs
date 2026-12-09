// <copyright file="TestConnectivityCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AiOrchestrator;

namespace FatturaFacile.Application.AiOrchestrator.Connectivity;

/// <summary>
/// Validates <see cref="TestConnectivityCommand"/> (the rules of the Laravel "TestConnectivityRequest").
/// </summary>
public sealed class TestConnectivityCommandValidator : OptionalFieldValidator<TestConnectivityCommand>
{
    /// <summary>The primary route.</summary>
    public const string Primary = "primary";

    /// <summary>The fallback route.</summary>
    public const string Fallback = "fallback";

    /// <summary>
    /// Initializes a new instance of the <see cref="TestConnectivityCommandValidator"/> class.
    /// </summary>
    public TestConnectivityCommandValidator()
    {
        RequiredChoice(c => c.TaskCapability, "task_capability", TaskCapabilities.All, _ => true);
        Choice(c => c.Target, "target", [Primary, Fallback]);
        Choice(c => c.Provider, "provider", OrchestratorProviders.All);
        Text(c => c.Model, "model", TenantAiProviderRouting.ModelMaxLength);
        Text(c => c.EndpointBaseUrl, "endpoint_base_url", TenantAiProviderRouting.EndpointMaxLength);
        Text(c => c.ApiKey, "api_key", 500);
    }
}
