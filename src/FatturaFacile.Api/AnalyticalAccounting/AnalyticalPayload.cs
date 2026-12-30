// <copyright file="AnalyticalPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AnalyticalAccounting.Centers;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Rules;
using FluentValidation;

namespace FatturaFacile.Api.AnalyticalAccounting;

/// <summary>Reads the JSON bodies and the query strings of the analytical accounting forms, reporting values of the wrong type with the validation errors.</summary>
public static class AnalyticalPayload
{
    /// <summary>Reads a new center.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateCenterCommand> CenterAsync(JsonElement body, IValidator<CreateCenterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCenterCommand
        {
            ParentId = reader.ReadGuid(body, "parent_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            NameTranslations = reader.ReadStringMap(body, "name_translations"),
            CenterType = reader.ReadString(body, "center_type"),
            Category = reader.ReadString(body, "category"),
            ManagerUserId = reader.ReadGuid(body, "manager_user_id"),
            ManagerName = reader.ReadString(body, "manager_name"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            DefaultProfitCenterId = reader.ReadGuid(body, "default_profit_center_id"),
            DefaultProjectId = reader.ReadGuid(body, "default_project_id"),
            DefaultProductLineId = reader.ReadGuid(body, "default_product_line_id"),
            DefaultCostElementType = reader.ReadString(body, "default_cost_element_type"),
            Metadata = reader.ReadStructure(body, "metadata"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a center.</summary>
    /// <param name="id">The center.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateCenterCommand> CenterChangeAsync(Guid id, JsonElement body, IValidator<UpdateCenterCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCenterCommand
        {
            Id = id,
            ParentId = reader.ReadGuid(body, "parent_id"),
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            NameTranslations = reader.ReadStringMap(body, "name_translations"),
            CenterType = reader.ReadString(body, "center_type"),
            Category = reader.ReadString(body, "category"),
            ManagerUserId = reader.ReadGuid(body, "manager_user_id"),
            ManagerName = reader.ReadString(body, "manager_name"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            DefaultProfitCenterId = reader.ReadGuid(body, "default_profit_center_id"),
            DefaultProjectId = reader.ReadGuid(body, "default_project_id"),
            DefaultProductLineId = reader.ReadGuid(body, "default_product_line_id"),
            DefaultCostElementType = reader.ReadString(body, "default_cost_element_type"),
            Metadata = reader.ReadStructure(body, "metadata"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new derivation rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateRuleCommand> RuleAsync(JsonElement body, IValidator<CreateRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRuleCommand
        {
            Name = reader.ReadString(body, "name"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            AccountingCauseId = reader.ReadGuid(body, "accounting_cause_id"),
            JournalType = reader.ReadString(body, "journal_type"),
            ProductId = reader.ReadGuid(body, "product_id"),
            ProductCategoryId = reader.ReadGuid(body, "product_category_id"),
            AccountId = reader.ReadGuid(body, "account_id"),
            CounterpartyType = reader.ReadString(body, "counterparty_type"),
            CounterpartyId = reader.ReadGuid(body, "counterparty_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ProfitCenterId = reader.ReadGuid(body, "profit_center_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            ProductLineId = reader.ReadGuid(body, "product_line_id"),
            CostElementType = reader.ReadString(body, "cost_element_type"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a derivation rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateRuleCommand> RuleChangeAsync(Guid id, JsonElement body, IValidator<UpdateRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRuleCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            AccountingCauseId = reader.ReadGuid(body, "accounting_cause_id"),
            JournalType = reader.ReadString(body, "journal_type"),
            ProductId = reader.ReadGuid(body, "product_id"),
            ProductCategoryId = reader.ReadGuid(body, "product_category_id"),
            AccountId = reader.ReadGuid(body, "account_id"),
            CounterpartyType = reader.ReadString(body, "counterparty_type"),
            CounterpartyId = reader.ReadGuid(body, "counterparty_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            ProfitCenterId = reader.ReadGuid(body, "profit_center_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            ProductLineId = reader.ReadGuid(body, "product_line_id"),
            CostElementType = reader.ReadString(body, "cost_element_type"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the filters of the list of centers from the query string.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters; an absent or blank filter is null.</returns>
    public static CenterFilter Filter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new CenterFilter(Value(query, "center_type"), Value(query, "category"), Value(query, "is_active"));
    }

    /// <summary>Reads one value of the query string.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="name">The name of the value.</param>
    /// <returns>The value, or null when it is absent or blank.</returns>
    public static string? Value(IQueryCollection query, string name)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
    }

    /// <summary>Reads a flag the way Laravel "boolean()" does: from the query string, or from the JSON body when the query has none.</summary>
    /// <param name="request">The request.</param>
    /// <param name="name">The name of the flag.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the flag is on.</returns>
    public static Task<bool> FlagAsync(HttpRequest request, string name, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Value(request.Query, name) is { } fromQuery
            ? Task.FromResult(AnalyticalJson.IsOn(fromQuery))
            : BodyFlagAsync(request, name, cancellationToken);
    }

    /// <summary>Reads the optional JSON body of a request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The body, or an undefined value when there is none or it is not valid JSON.</returns>
    public static Task<JsonElement> BodyAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ReadBodyAsync(request, cancellationToken);
    }

    private static async Task<JsonElement> ReadBodyAsync(HttpRequest request, CancellationToken cancellationToken)
    {
        // A chunked body has no declared length; only a declared empty one is known to be absent
        if (request.ContentLength is 0 || !request.HasJsonContentType())
        {
            return default;
        }

        try
        {
            using var document = await JsonDocument.ParseAsync(request.Body, cancellationToken: cancellationToken).ConfigureAwait(false);
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            return default;
        }
    }

    private static async Task<bool> BodyFlagAsync(HttpRequest request, string name, CancellationToken cancellationToken)
    {
        // A chunked body has no declared length; only a declared empty one is known to be absent
        if (request.ContentLength is 0 || !request.HasJsonContentType())
        {
            return false;
        }

        try
        {
            using var document = await JsonDocument.ParseAsync(request.Body, cancellationToken: cancellationToken).ConfigureAwait(false);
            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty(name, out var value)
                && FlagOn(value);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static bool FlagOn(JsonElement value) =>
        value.ValueKind == JsonValueKind.True
        || (value.ValueKind == JsonValueKind.String && AnalyticalJson.IsOn(value.GetString()))
        || IsOne(value);

    private static bool IsOne(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) && number == 1;
}
