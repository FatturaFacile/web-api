// <copyright file="WorkflowMatrixPicker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Matrices;

/// <summary>
/// Picks the matrix of a document: the first ordinary one (by priority) whose conditions hold and that has a tier for the
/// amount, else the default one, else the first fallback approver. There is never an implicit approval.
/// </summary>
public static class WorkflowMatrixPicker
{
    /// <summary>Evaluates the matrices.</summary>
    /// <param name="matrices">The active matrices of the subject type.</param>
    /// <param name="attributes">The document attributes, as a JSON object.</param>
    /// <param name="functionalAmount">The amount in the currency of the company.</param>
    /// <param name="converted">The document amount in the currencies of the tiers.</param>
    /// <returns>The result.</returns>
    public static WorkflowMatrixResult Pick(
        IReadOnlyList<WorkflowApprovalMatrix> matrices,
        JsonElement attributes,
        decimal functionalAmount,
        IReadOnlyDictionary<string, decimal> converted)
    {
        ArgumentNullException.ThrowIfNull(matrices);
        ArgumentNullException.ThrowIfNull(converted);
        List<WorkflowApprovalMatrix> ordered = [.. matrices.OrderBy(m => m.Priority).ThenBy(m => m.Code, StringComparer.Ordinal)];
        foreach (var isDefault in new[] { false, true })
        {
            foreach (var matrix in ordered.Where(m => m.IsDefault == isDefault))
            {
                if (!Matches(matrix, attributes, functionalAmount))
                {
                    continue;
                }

                List<WorkflowMatrixTier> tiers = [.. Tiers(matrix).Where(t => Covers(t, functionalAmount, converted))];
                var auto = matrix.AutoApproveBelow is { } limit && functionalAmount < limit;
                if (tiers.Count > 0 || auto)
                {
                    return new WorkflowMatrixResult(matrix, tiers, isDefault, UsedFallback: false, auto);
                }
            }
        }

        var fallback = ordered.Find(m => m.FallbackApproverType is not null && !string.IsNullOrEmpty(m.FallbackApproverValue));
        if (fallback is null)
        {
            return new WorkflowMatrixResult(Matrix: null, [], UsedDefault: false, UsedFallback: false, AutoApproved: false);
        }

        var tier = new WorkflowMatrixTier
        {
            TierLevel = 1,
            ApproverType = fallback.FallbackApproverType!,
            ApproverValue = fallback.FallbackApproverValue!,
            ApprovalType = WorkflowApprovalTypes.OrParallel,
        };
        return new WorkflowMatrixResult(fallback, [tier], fallback.IsDefault, UsedFallback: true, AutoApproved: false);
    }

    /// <summary>The tiers of a matrix.</summary>
    /// <param name="matrix">The matrix.</param>
    /// <returns>The tiers.</returns>
    public static IReadOnlyList<WorkflowMatrixTier> Tiers(WorkflowApprovalMatrix matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        return JsonSerializer.Deserialize<List<WorkflowMatrixTier>>(matrix.TiersJson) ?? [];
    }

    private static bool Covers(WorkflowMatrixTier tier, decimal functionalAmount, IReadOnlyDictionary<string, decimal> converted)
    {
        var amount = tier.Currency is { } currency && converted.TryGetValue(currency, out var value) ? value : functionalAmount;
        var tooSmall = tier.ThresholdMin is { } min && (amount < min || (amount == min && !tier.ThresholdMinInclusive));
        return !tooSmall && (tier.ThresholdMax is not { } max || amount <= max);
    }

    private static bool Matches(WorkflowApprovalMatrix matrix, JsonElement attributes, decimal functionalAmount) =>
        (JsonSerializer.Deserialize<List<WorkflowMatrixCondition>>(matrix.ConditionsJson) ?? []).TrueForAll(c => Holds(c, attributes, functionalAmount));

    private static bool Holds(WorkflowMatrixCondition condition, JsonElement attributes, decimal functionalAmount)
    {
        var actual = Attribute(condition.Field, attributes, functionalAmount);
        var list = Items(condition.Value);
        var expected = Text(condition.Value);
        return condition.Operator switch
        {
            WorkflowMatrixOperators.Equal => actual is not null && Same(actual, expected),
            WorkflowMatrixOperators.NotEqual => actual is null || !Same(actual, expected),
            WorkflowMatrixOperators.In => actual is not null && list.Exists(v => Same(actual, v)),
            WorkflowMatrixOperators.NotIn => actual is null || !list.Exists(v => Same(actual, v)),
            WorkflowMatrixOperators.Between => Between(Number(actual), list),
            WorkflowMatrixOperators.Greater => Number(actual) > Number(expected),
            WorkflowMatrixOperators.GreaterOrEqual => Number(actual) >= Number(expected),
            WorkflowMatrixOperators.Less => Number(actual) < Number(expected),
            WorkflowMatrixOperators.LessOrEqual => Number(actual) <= Number(expected),
            _ => false,
        };
    }

    private static string? Attribute(string field, JsonElement attributes, decimal functionalAmount)
    {
        var sent = attributes.ValueKind == JsonValueKind.Object && attributes.TryGetProperty(field, out var found) ? Text(found) : null;
        return string.Equals(field, "amount_functional", StringComparison.Ordinal) ? functionalAmount.ToString(CultureInfo.InvariantCulture) : sent;
    }

    private static List<string?> Items(JsonElement value) =>
        value.ValueKind == JsonValueKind.Array ? Texts(value) : [];

    private static List<string?> Texts(JsonElement array)
    {
        List<string?> texts = [];
        for (var i = 0; i < array.GetArrayLength(); i++)
        {
            texts.Add(Text(array[i]));
        }

        return texts;
    }

    private static bool Between(decimal? actual, List<string?> bounds) =>
        bounds.Count == 2 && actual >= Number(bounds[0]) && actual <= Number(bounds[1]);

    private static bool Same(string actual, string? expected)
    {
        var numeric = Number(actual) is { } left && Number(expected) == left;
        return expected is not null && (numeric || string.Equals(Flag(actual), Flag(expected), StringComparison.OrdinalIgnoreCase));
    }

    private static string Flag(string value)
    {
        var no = string.Equals(value, "false", StringComparison.OrdinalIgnoreCase) ? "0" : value;
        return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase) ? "1" : no;
    }

    private static decimal? Number(string? value) =>
        decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;

    private static string? Text(JsonElement value) => value.ValueKind == JsonValueKind.String
        ? value.GetString()
        : Literal(value);

    private static string? Literal(JsonElement value) =>
        value.ValueKind is JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False ? value.GetRawText() : null;
}
