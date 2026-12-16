// <copyright file="ControllingAnalysisPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Controlling.Allocations;
using FatturaFacile.Application.Controlling.Margins;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Controlling;

/// <summary>Reads the bodies of the overhead allocation and the query string of the margin reports.</summary>
public static class ControllingAnalysisPayload
{
    /// <summary>Reads a new allocation rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateAllocationRuleCommand> RuleAsync(JsonElement body, IValidator<CreateAllocationRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateAllocationRuleCommand
        {
            Name = reader.ReadString(body, "name"),
            SourceCostCenterId = reader.ReadGuid(body, "source_cost_center_id"),
            DriverType = reader.ReadString(body, "driver_type"),
            StepOrder = reader.ReadInt(body, "step_order"),
            Recipients = Recipients(reader, body),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an allocation rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateAllocationRuleCommand> RuleChangeAsync(Guid id, JsonElement body, IValidator<UpdateAllocationRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateAllocationRuleCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            SourceCostCenterId = reader.ReadGuid(body, "source_cost_center_id"),
            DriverType = reader.ReadString(body, "driver_type"),
            StepOrder = reader.ReadInt(body, "step_order"),
            Recipients = Recipients(reader, body),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the month of a preview.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<PreviewAllocationCommand> PreviewAsync(JsonElement body, IValidator<PreviewAllocationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PreviewAllocationCommand { FiscalYear = reader.ReadInt(body, "fiscal_year"), FiscalMonth = reader.ReadInt(body, "fiscal_month") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the month of a run.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ExecuteAllocationCommand> ExecuteAsync(JsonElement body, IValidator<ExecuteAllocationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExecuteAllocationCommand { FiscalYear = reader.ReadInt(body, "fiscal_year"), FiscalMonth = reader.ReadInt(body, "fiscal_month") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the query string of the margin reports; "drill_path[0][dimension]" and "drill_path[0][value]" give the drill path.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query string; an absent or blank value is null.</returns>
    public static MarginFilter Margins(IQueryCollection query) => new()
    {
        DateFrom = ControllingPayload.Value(query, "date_from"),
        DateTo = ControllingPayload.Value(query, "date_to"),
        MarginTier = ControllingPayload.Value(query, "margin_tier"),
        CompareMode = ControllingPayload.Value(query, "compare_mode"),
        GroupBy = ControllingPayload.Value(query, "group_by"),
        RowDimension = ControllingPayload.Value(query, "row_dimension"),
        ColDimension = ControllingPayload.Value(query, "col_dimension"),
        Measure = ControllingPayload.Value(query, "measure"),
        Sort = ControllingPayload.Value(query, "sort"),
        Direction = ControllingPayload.Value(query, "direction"),
        Page = ControllingPayload.Value(query, "page"),
        PerPage = ControllingPayload.Value(query, "per_page"),
        Format = ControllingPayload.Value(query, "format"),
        Values = MarginContract.Filters
            .Select(name => (Name: name, Value: ControllingPayload.Value(query, name)))
            .Where(f => f.Value is not null)
            .ToDictionary(f => f.Name, f => f.Value!, StringComparer.Ordinal),
        DrillPath = DrillPath(query),
    };

    private static List<MarginDrillStep> DrillPath(IQueryCollection query)
    {
        var path = new List<MarginDrillStep>();
        for (var index = 0; index <= 8; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"drill_path[{index}]");
            var dimension = ControllingPayload.Value(query, $"{prefix}[dimension]");
            var value = ControllingPayload.Value(query, $"{prefix}[value]");
            if (dimension is null && value is null)
            {
                break;
            }

            path.Add(new MarginDrillStep(dimension, value));
        }

        return path;
    }

    private static Optional<IReadOnlyList<AllocationRecipientInput>?> Recipients(JsonFieldReader reader, JsonElement body)
    {
        var items = reader.ReadArray(body, "recipients");
        return !items.HasValue || items.Value is null
            ? default
            : new Optional<IReadOnlyList<AllocationRecipientInput>?>([.. items.Value.Select((item, index) => Recipient(reader, item, index))]);
    }

    private static AllocationRecipientInput Recipient(JsonFieldReader reader, JsonElement item, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"recipients.{index}");
        return new AllocationRecipientInput(
            reader.ReadString(item, "type", $"{prefix}.type").Value,
            reader.ReadGuid(item, "id", $"{prefix}.id").Value,
            reader.ReadDecimal(item, "weight", $"{prefix}.weight").Value);
    }
}
