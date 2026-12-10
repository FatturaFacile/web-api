// <copyright file="RoutingPresets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiGovernance.Routing;

/// <summary>
/// The baseline routing rules (Laravel "AiPolicyService::ensurePresets" and "config/ai_governance.php" presets): local models for
/// every class, a Swiss region cloud deployment as the cloud option for public and internal data. It is idempotent: only a company
/// without any routing rule (deleted ones included) receives the baseline. The caller saves the unit of work.
/// </summary>
/// <param name="rules">The routing rules.</param>
/// <param name="history">The history of the rules of the company.</param>
public sealed class RoutingPresets(IRepository<TenantLlmRoutingPolicy> rules, IRoutingPolicyHistory history)
{
    /// <summary>The model of the local baseline rules.</summary>
    public const string LocalModel = "llama3.1:8b";

    /// <summary>The endpoint of the local baseline rules.</summary>
    public const string LocalEndpoint = "http://localhost:11434";

    /// <summary>The model of the cloud baseline rules.</summary>
    public const string CloudModel = "gpt-4o-mini";

    /// <summary>The endpoint of the cloud baseline rules.</summary>
    public const string CloudEndpoint = "https://example-ch-north.openai.azure.com";

    private bool _ensured;

    /// <summary>Adds the baseline when the company never had a routing rule.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the baseline is added to the unit of work.</returns>
    public async Task EnsureAsync(CancellationToken cancellationToken)
    {
        if (_ensured)
        {
            return;
        }

        _ensured = true;
        if (await history.AnyEverAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        foreach (var dataClass in DataSensitivityClasses.All)
        {
            await rules.AddAsync(Local(dataClass), cancellationToken).ConfigureAwait(false);
        }

        // The cloud option needs the key of the company: it stays inactive until the data protection officer activates it.
        foreach (var dataClass in new[] { DataSensitivityClasses.Public, DataSensitivityClasses.Internal })
        {
            await rules.AddAsync(Cloud(dataClass), cancellationToken).ConfigureAwait(false);
        }
    }

    private static TenantLlmRoutingPolicy Local(string dataClass) => new()
    {
        DataSensitivityClass = dataClass,
        PrimaryProvider = LlmProviders.Ollama,
        ModelName = LocalModel,
        EndpointUrl = LocalEndpoint,
        RegionCode = RegionCodes.Ch,
        IsSovereignLocal = true,
        ZeroDataRetention = true,
        IsActive = true,
    };

    private static TenantLlmRoutingPolicy Cloud(string dataClass) => new()
    {
        DataSensitivityClass = dataClass,
        PrimaryProvider = LlmProviders.AzureOpenAiChNorth,
        ModelName = CloudModel,
        EndpointUrl = CloudEndpoint,
        RegionCode = RegionCodes.Ch,
        IsSovereignLocal = false,
        ZeroDataRetention = true,
        IsActive = false,
    };
}
