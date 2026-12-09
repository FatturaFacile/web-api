// <copyright file="AiOrchestratorPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AiOrchestrator.Budget;
using FatturaFacile.Application.AiOrchestrator.Connectivity;
using FatturaFacile.Application.AiOrchestrator.Policies;
using FatturaFacile.Application.AiOrchestrator.Residency;
using FatturaFacile.Application.AiOrchestrator.Telemetry;
using FluentValidation;

namespace FatturaFacile.Api.AiOrchestrator;

/// <summary>
/// Reads the JSON bodies and the query strings of the AI orchestrator, reporting values of the wrong type with the validation errors.
/// </summary>
public static class AiOrchestratorPayload
{
    /// <summary>Reads the routing of a capability.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfigureRoutingPolicyCommand> PolicyAsync(string capability, JsonElement body, IValidator<ConfigureRoutingPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfigureRoutingPolicyCommand(capability)
        {
            PrimaryProvider = reader.ReadString(body, "primary_provider"),
            ModelIdentifier = reader.ReadString(body, "model_identifier"),
            FallbackProvider = reader.ReadString(body, "fallback_provider"),
            FallbackModelIdentifier = reader.ReadString(body, "fallback_model_identifier"),
            EndpointBaseUrl = reader.ReadString(body, "endpoint_base_url"),
            ApiKey = reader.ReadString(body, "api_key"),
            RemoveApiKey = reader.ReadBoolean(body, "remove_api_key"),
            FallbackEndpointBaseUrl = reader.ReadString(body, "fallback_endpoint_base_url"),
            FallbackApiKey = reader.ReadString(body, "fallback_api_key"),
            RemoveFallbackApiKey = reader.ReadBoolean(body, "remove_fallback_api_key"),
            DataResidencyMode = reader.ReadString(body, "data_residency_mode"),
            EnablePiiScrubbingBeforeCloudCall = reader.ReadBoolean(body, "enable_pii_scrubbing_before_cloud_call"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the data residency mode.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SetResidencyCommand> ResidencyAsync(JsonElement body, IValidator<SetResidencyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SetResidencyCommand { DataResidencyMode = reader.ReadString(body, "data_residency_mode") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the monthly budget.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SetBudgetCapCommand> BudgetCapAsync(JsonElement body, IValidator<SetBudgetCapCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SetBudgetCapCommand
        {
            MonthlyTokenBudgetCapAmount = reader.ReadDecimal(body, "monthly_token_budget_cap_amount"),
            BudgetCurrency = reader.ReadString(body, "budget_currency"),
            DegradeToLocalOnBudgetExceeded = reader.ReadBoolean(body, "degrade_to_local_on_budget_exceeded"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the connection test.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TestConnectivityCommand> ConnectivityAsync(JsonElement body, IValidator<TestConnectivityCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TestConnectivityCommand
        {
            TaskCapability = reader.ReadString(body, "task_capability"),
            Target = reader.ReadString(body, "target"),
            Provider = reader.ReadString(body, "provider"),
            Model = reader.ReadString(body, "model"),
            EndpointBaseUrl = reader.ReadString(body, "endpoint_base_url"),
            ApiKey = reader.ReadString(body, "api_key"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the period of the consumption report from the query string.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<GetConsumptionQuery> ConsumptionAsync(IQueryCollection query, IValidator<GetConsumptionQuery> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var name in new[] { "from", "to" })
        {
            if (query.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value.ToString()))
            {
                values[name] = value.ToString();
            }
        }

        var body = JsonSerializer.SerializeToElement(values);
        var reader = new JsonFieldReader();
        var command = new GetConsumptionQuery { From = reader.ReadDateOnly(body, "from"), To = reader.ReadDateOnly(body, "to") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
