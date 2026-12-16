// <copyright file="ControllingBudgetPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Controlling.Budgets;
using FatturaFacile.Application.Controlling.Variance;
using FluentValidation;

namespace FatturaFacile.Api.Controlling;

/// <summary>Reads the bodies of the budgets and the query string of the variance reports.</summary>
public static class ControllingBudgetPayload
{
    /// <summary>Reads a new plan.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateBudgetPlanCommand> PlanAsync(JsonElement body, IValidator<CreateBudgetPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateBudgetPlanCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            FiscalYear = reader.ReadInt(body, "fiscal_year"),
            PlanType = reader.ReadString(body, "plan_type"),
            CurrencyCode = reader.ReadString(body, "currency_code"),
            CutoffMonth = reader.ReadInt(body, "cutoff_month"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateBudgetPlanCommand> PlanChangeAsync(Guid id, JsonElement body, IValidator<UpdateBudgetPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateBudgetPlanCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            FiscalYear = reader.ReadInt(body, "fiscal_year"),
            PlanType = reader.ReadString(body, "plan_type"),
            CurrencyCode = reader.ReadString(body, "currency_code"),
            CutoffMonth = reader.ReadInt(body, "cutoff_month"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the copy of a plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CloneBudgetPlanCommand> CloneAsync(Guid id, JsonElement body, IValidator<CloneBudgetPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CloneBudgetPlanCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            UpliftPercent = reader.ReadDecimal(body, "uplift_percent"),
            PlanType = reader.ReadString(body, "plan_type"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the seeding from the previous year.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<SeedBudgetPlanCommand> SeedAsync(JsonElement body, IValidator<SeedBudgetPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SeedBudgetPlanCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            FiscalYear = reader.ReadInt(body, "fiscal_year"),
            UpliftPercent = reader.ReadDecimal(body, "uplift_percent"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the bulk edit of the lines.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body: "lines".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<BulkBudgetLinesCommand> LinesAsync(Guid id, JsonElement body, IValidator<BulkBudgetLinesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "lines");
        var command = new BulkBudgetLinesCommand
        {
            Id = id,
            Lines = items.HasValue && items.Value is not null ? [.. items.Value.Select((item, index) => Line(reader, item, index))] : [],
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the rolling forecast of a plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body; "overrides" maps a budget line to amounts by month.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<GenerateRollingForecastCommand> ForecastAsync(Guid id, JsonElement body, IValidator<GenerateRollingForecastCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateRollingForecastCommand
        {
            Id = id,
            CutoffMonth = reader.ReadInt(body, "cutoff_month"),
            Method = reader.ReadString(body, "method"),
            Code = reader.ReadString(body, "code"),
            Overrides = Overrides(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the query string of the variance reports.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query string; an absent or blank value is null.</returns>
    public static VarianceFilter Variance(IQueryCollection query) => new()
    {
        BudgetId = ControllingPayload.Value(query, "budget_id"),
        ForecastId = ControllingPayload.Value(query, "forecast_id"),
        GroupBy = ControllingPayload.Value(query, "group_by"),
        PeriodMode = ControllingPayload.Value(query, "period_mode"),
        Month = ControllingPayload.Value(query, "month"),
        FiscalYear = ControllingPayload.Value(query, "fiscal_year"),
    };

    private static BudgetLineInput Line(JsonFieldReader reader, JsonElement item, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
        var months = new Dictionary<int, decimal>();
        for (var month = 1; month <= 12; month++)
        {
            var name = string.Create(CultureInfo.InvariantCulture, $"month_{month:D2}");
            var amount = reader.ReadDecimal(item, name, prefix + name);
            if (amount.HasValue)
            {
                months[month] = amount.Value ?? 0m;
            }
        }

        return new BudgetLineInput
        {
            Id = reader.ReadGuid(item, "id", prefix + "id"),
            NatureType = reader.ReadString(item, "nature_type", prefix + "nature_type"),
            AccountCode = reader.ReadString(item, "account_code", prefix + "account_code"),
            CostCenterId = reader.ReadGuid(item, "cost_center_id", prefix + "cost_center_id"),
            JobId = reader.ReadGuid(item, "job_id", prefix + "job_id"),
            ProductFamilyId = reader.ReadGuid(item, "product_family_id", prefix + "product_family_id"),
            CustomerId = reader.ReadGuid(item, "customer_id", prefix + "customer_id"),
            SalesAgentId = reader.ReadGuid(item, "sales_agent_id", prefix + "sales_agent_id"),
            ProductionDepartmentId = reader.ReadGuid(item, "production_department_id", prefix + "production_department_id"),
            CountryCode = reader.ReadString(item, "country_code", prefix + "country_code"),
            RegionCode = reader.ReadString(item, "region_code", prefix + "region_code"),
            TargetQuantity = reader.ReadDecimal(item, "target_quantity", prefix + "target_quantity"),
            TargetMarginPercent = reader.ReadDecimal(item, "target_margin_percent", prefix + "target_margin_percent"),
            AnnualTotal = reader.ReadDecimal(item, "annual_total", prefix + "annual_total"),
            DistributionDriver = reader.ReadString(item, "distribution_driver", prefix + "distribution_driver"),
            Weights = reader.ReadDecimalList(item, "weights", prefix + "weights"),
            Months = months,
        };
    }

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The object enumerator is a struct whose Dispose is a no-op; foreach disposes it.")]
    private static Dictionary<Guid, IReadOnlyDictionary<int, decimal>> Overrides(JsonFieldReader reader, JsonElement body)
    {
        var result = new Dictionary<Guid, IReadOnlyDictionary<int, decimal>>();
        var sent = reader.ReadObject(body, "overrides");
        if (!sent.HasValue || sent.Value is null)
        {
            return result;
        }

        foreach (var (key, amounts) in sent.Value)
        {
            // A key that is not a line identifier can match no line: it is ignored, as Laravel does.
            if (!Guid.TryParse(key, out var line) || amounts.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            var months = new Dictionary<int, decimal>();
            foreach (var property in amounts.EnumerateObject())
            {
                var name = property.Name;
                var amount = reader.ReadDecimal(amounts, name, $"overrides.{key}.{name}");
                if (amount.Value is { } value && int.TryParse(name, NumberStyles.None, CultureInfo.InvariantCulture, out var month))
                {
                    months[month] = value;
                }
            }

            result[line] = months;
        }

        return result;
    }
}
