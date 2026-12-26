// <copyright file="BulkUpdatePlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Checks a bulk update and computes the new values.</summary>
/// <param name="selector">The record selector.</param>
/// <param name="adapters">The adapters.</param>
/// <param name="texts">The texts.</param>
public sealed class BulkUpdatePlanner(BulkRecordSelector selector, BulkRecordAdapters adapters, BulkTexts texts)
{
    private const string Set = "set";

    private const string Clear = "clear";

    /// <summary>Computes the new values of one record.</summary>
    /// <param name="changes">The changes.</param>
    /// <param name="record">The record.</param>
    /// <returns>The values by column and the problems.</returns>
    public static (IReadOnlyDictionary<string, string?> Values, IReadOnlyList<BulkIssue> Issues) Compute(IReadOnlyList<BulkPlannedChange> changes, BulkRecord record)
    {
        ArgumentNullException.ThrowIfNull(changes);
        ArgumentNullException.ThrowIfNull(record);
        var values = new Dictionary<string, string?>(StringComparer.Ordinal);
        var issues = new List<BulkIssue>();
        foreach (var change in changes)
        {
            var field = change.Field;
            if (!change.IsArithmetic)
            {
                values[field.Column] = change.Value;
                continue;
            }

            var next = Arithmetic(change, record.Values.GetValueOrDefault(field.Column));
            if (next is null || next < field.Min || next > field.Max)
            {
                var range = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["min"] = field.Min?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
                    ["max"] = field.Max?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
                };
                issues.Add(new BulkIssue(field.Name, field.Name, "out_of_range", BulkQualityCatalog.Error, range));
                continue;
            }

            values[field.Column] = BulkTextFormat.Number(next);
        }

        return (values, issues);
    }

    /// <summary>Checks the request and selects the records.</summary>
    /// <param name="input">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    public Task<BulkUpdatePlan> PlanAsync(BulkUpdateInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return PlanCoreAsync(input, cancellationToken);
    }

    private static decimal? Arithmetic(BulkPlannedChange change, string? current)
    {
        var start = decimal.TryParse(current, NumberStyles.Number, CultureInfo.InvariantCulture, out var number) ? number : 0m;
        try
        {
            var next = change.Mode switch
            {
                "increase_percent" => start * (1 + (change.Amount / 100)),
                "decrease_percent" => start * (1 - (change.Amount / 100)),
                "increase_amount" => start + change.Amount,
                _ => start - change.Amount,
            };
            return Math.Round(next, change.Field.Type == BulkFieldType.WholeNumber ? 0 : 2, MidpointRounding.AwayFromZero);
        }
        catch (OverflowException)
        {
            return null;
        }
    }

    private async Task<BulkUpdatePlan> PlanCoreAsync(BulkUpdateInput input, CancellationToken cancellationToken)
    {
        var entity = BulkEntityRegistry.Find(input.Entity)!;
        if (!entity.Importable || !entity.Fields.Any(f => f.BulkUpdatable))
        {
            throw await texts.RejectionAsync("entity", "entity_not_updatable", cancellationToken).ConfigureAwait(false);
        }

        var changes = new List<BulkPlannedChange>();
        foreach (var (change, index) in input.Changes!.Select((c, i) => (c, i)))
        {
            changes.Add(await CheckAsync(entity, change, $"changes.{index.ToString(CultureInfo.InvariantCulture)}", cancellationToken).ConfigureAwait(false));
        }

        // An unrestricted selection would rewrite the whole table.
        if (!BulkRecordSelector.Narrows(input))
        {
            throw await texts.RejectionAsync("ids", "empty_selection", cancellationToken).ConfigureAwait(false);
        }

        var records = await selector.SelectAsync(entity, input, cancellationToken).ConfigureAwait(false);
        return new BulkUpdatePlan(entity, changes, records);
    }

    private async Task<BulkPlannedChange> CheckAsync(BulkEntityDefinition entity, BulkUpdateChangeInput? change, string key, CancellationToken cancellationToken)
    {
        var name = change?.Field ?? string.Empty;
        Task<FatturaFacile.Application.Exceptions.RequestValidationException> Reject(string part, string code, IReadOnlyDictionary<string, string>? parameters = null) =>
            texts.RejectionAsync($"{key}.{part}", code, cancellationToken, parameters ?? new Dictionary<string, string>(StringComparer.Ordinal) { ["field"] = name });

        if (entity.Field(name) is not { BulkUpdatable: true } field)
        {
            throw await Reject("field", "field_not_updatable").ConfigureAwait(false);
        }

        var mode = change!.Mode ?? string.Empty;
        var planned = new BulkPlannedChange(field, mode, Value: null, Amount: 0m, BulkJsonValues.Text(change.Value));
        var numeric = field.Type is BulkFieldType.Number or BulkFieldType.WholeNumber;
        if (!BulkValueNames.BulkUpdateModes.Contains(mode, StringComparer.Ordinal) || (planned.IsArithmetic && !numeric))
        {
            throw await Reject("mode", "invalid_mode").ConfigureAwait(false);
        }

        if (string.Equals(mode, Clear, StringComparison.Ordinal))
        {
            // Required fields and fields with a default are never emptied.
            return field.Required || field.Default is not null
                ? throw await Reject("mode", "cannot_clear_required").ConfigureAwait(false)
                : planned;
        }

        if (planned.Raw is not { } raw)
        {
            throw await Reject("value", "required").ConfigureAwait(false);
        }

        if (!string.Equals(mode, Set, StringComparison.Ordinal))
        {
            return BulkValueParser.ParseNumber(raw) is { } amount && Math.Abs(amount) <= 1_000_000_000_000m
                ? planned with { Amount = amount }
                : throw await Reject("value", "invalid_number").ConfigureAwait(false);
        }

        if (field.LookupEntity is { } source)
        {
            var lookup = await adapters.For(source).LookupAsync(cancellationToken).ConfigureAwait(false);
            return lookup.TryGetValue(raw.ToUpperInvariant(), out var id)
                ? planned with { Value = id.ToString("D") }
                : throw await Reject("value", "orphan_reference", new Dictionary<string, string>(StringComparer.Ordinal) { ["value"] = raw }).ConfigureAwait(false);
        }

        var parsed = BulkValueParser.Parse(field, raw);
        return parsed.Error is { } code
            ? throw await Reject("value", code, parsed.Parameters).ConfigureAwait(false)
            : planned with { Value = parsed.Value };
    }
}
