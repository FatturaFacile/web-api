// <copyright file="AiGovernancePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AiGovernance.Budgets;
using FatturaFacile.Application.AiGovernance.Hitl;
using FatturaFacile.Application.AiGovernance.OptOuts;
using FatturaFacile.Application.AiGovernance.Playground;
using FatturaFacile.Application.AiGovernance.Policy;
using FatturaFacile.Application.AiGovernance.RoutingPolicies;
using FluentValidation;

namespace FatturaFacile.Api.AiGovernance;

/// <summary>
/// Reads the JSON bodies of the AI governance, reporting values of the wrong type with the validation errors.
/// </summary>
public static class AiGovernancePayload
{
    /// <summary>Reads a new budget.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateBudgetCommand> CreateBudgetAsync(JsonElement body, IValidator<CreateBudgetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithBudgetFields(reader, body, new CreateBudgetCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a budget.</summary>
    /// <param name="id">The budget.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateBudgetCommand> UpdateBudgetAsync(Guid id, JsonElement body, IValidator<UpdateBudgetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithBudgetFields(reader, body, new UpdateBudgetCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the approval of a result.</summary>
    /// <param name="auditLogId">The record of the register.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApproveHitlCommand> ApproveAsync(Guid auditLogId, JsonElement body, IValidator<ApproveHitlCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveHitlCommand { AuditLogId = auditLogId, Notes = reader.ReadString(body, "notes") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the rejection of a result.</summary>
    /// <param name="auditLogId">The record of the register.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectHitlCommand> RejectAsync(Guid auditLogId, JsonElement body, IValidator<RejectHitlCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectHitlCommand { AuditLogId = auditLogId, Notes = reader.ReadString(body, "notes") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of the AI policy.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdatePolicyCommand> UpdatePolicyAsync(JsonElement body, IValidator<UpdatePolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePolicyCommand(new PolicyFields
        {
            IsAiEnabled = reader.ReadBoolean(body, "is_ai_enabled"),
            DefaultRedactionMode = reader.ReadString(body, "default_redaction_mode"),
            VaultTtlSeconds = reader.ReadInt(body, "vault_ttl_seconds"),
            RequireHitlForAccounting = reader.ReadBoolean(body, "require_hitl_for_accounting"),
            RequireHitlForTax = reader.ReadBoolean(body, "require_hitl_for_tax"),
            RequireHitlForHr = reader.ReadBoolean(body, "require_hitl_for_hr"),
            ZeroDataRetentionEnforced = reader.ReadBoolean(body, "zero_data_retention_enforced"),
            AllowedRegions = reader.ReadStringList(body, "allowed_regions"),
            PiiEntityRules = reader.ReadObject(body, "pii_entity_rules"),
        });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the registration of an objection.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateOptOutCommand> CreateOptOutAsync(JsonElement body, IValidator<CreateOptOutCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateOptOutCommand(reader.ReadString(body, "subject_type").Value, reader.ReadGuid(body, "subject_id").Value, reader.ReadString(body, "reason").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of the own objection.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateSelfOptOutCommand> UpdateSelfOptOutAsync(JsonElement body, IValidator<UpdateSelfOptOutCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateSelfOptOutCommand(reader.ReadBoolean(body, "opted_out").Value, reader.ReadString(body, "reason").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the text of the redaction sandbox.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<TestRedactionQuery> TestRedactionAsync(JsonElement body, IValidator<TestRedactionQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new TestRedactionQuery(
            reader.ReadString(body, "text").Value,
            reader.ReadString(body, "data_sensitivity_class").Value,
            reader.ReadString(body, "feature_code").Value,
            reader.ReadString(body, "redaction_mode").Value,
            reader.ReadString(body, "action_category").Value);
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads a new routing rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRoutingPolicyCommand> CreateRoutingPolicyAsync(JsonElement body, IValidator<CreateRoutingPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithRoutingFields(reader, body, new CreateRoutingPolicyCommand());
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a routing rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRoutingPolicyCommand> UpdateRoutingPolicyAsync(Guid id, JsonElement body, IValidator<UpdateRoutingPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithRoutingFields(reader, body, new UpdateRoutingPolicyCommand { Id = id });
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static T WithRoutingFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : RoutingPolicyFields =>
        (T)((RoutingPolicyFields)command with
        {
            DataSensitivityClass = reader.ReadString(body, "data_sensitivity_class"),
            FeatureModule = reader.ReadString(body, "feature_module"),
            PrimaryProvider = reader.ReadString(body, "primary_provider"),
            FallbackProvider = reader.ReadString(body, "fallback_provider"),
            ModelName = reader.ReadString(body, "model_name"),
            EndpointUrl = reader.ReadString(body, "endpoint_url"),
            RegionCode = reader.ReadString(body, "region_code"),
            IsSovereignLocal = reader.ReadBoolean(body, "is_sovereign_local"),
            ZeroDataRetention = reader.ReadBoolean(body, "zero_data_retention"),
            FallbackModelName = reader.ReadString(body, "fallback_model_name"),
            FallbackEndpointUrl = reader.ReadString(body, "fallback_endpoint_url"),
            FallbackRegionCode = reader.ReadString(body, "fallback_region_code"),
            FallbackZeroDataRetention = reader.ReadBoolean(body, "fallback_zero_data_retention"),
            ApiKey = reader.ReadString(body, "api_key"),
            MaxTokensPerRequest = reader.ReadInt(body, "max_tokens_per_request"),
            TemperatureCap = reader.ReadDecimal(body, "temperature_cap"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        });

    private static T WithBudgetFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : BudgetFields =>
        (T)((BudgetFields)command with
        {
            UserId = reader.ReadGuid(body, "user_id"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            FeatureCode = reader.ReadString(body, "feature_code"),
            Currency = reader.ReadString(body, "currency"),
            MonthlyTokenLimit = reader.ReadDecimal(body, "monthly_token_limit"),
            MonthlyCostLimit = reader.ReadDecimal(body, "monthly_cost_limit"),
            AlertThresholdPercent = reader.ReadInt(body, "alert_threshold_percent"),
            HardCapEnabled = reader.ReadBoolean(body, "hard_cap_enabled"),
        });
}
