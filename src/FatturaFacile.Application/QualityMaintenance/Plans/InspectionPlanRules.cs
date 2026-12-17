// <copyright file="InspectionPlanRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.QualityMaintenance.Plans;

/// <summary>The input rules of inspection plans.</summary>
/// <param name="products">The products.</param>
public sealed partial class InspectionPlanRules(IRepository<CatalogProduct> products)
{
    private const int MaxItems = 200;

    private const decimal Bound = 999_999_999m;

    [GeneratedRegex(@"^[A-Za-z0-9_.\-/]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodePattern { get; }

    /// <summary>Checks the code of a new plan.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="code">The code.</param>
    public static void CheckCode(ICollection<ValidationFailure> failures, string? code)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (string.IsNullOrWhiteSpace(code))
        {
            ContractRules.Add(failures, "code", "The code field is required.");
        }
        else if (code.Length > 60 || !CodePattern.IsMatch(code))
        {
            ContractRules.Add(failures, "code", "The code field format is invalid.");
        }
    }

    /// <summary>Checks the fields of a plan.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the plan is being created.</param>
    public static void Check(ICollection<ValidationFailure> failures, InspectionPlanFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "name", body.Name, required, 200);
        ContractRules.OneOf(failures, "scope", body.Scope, required, QmcVocabulary.Scopes);
        ContractRules.Text(failures, "item_category", body.ItemCategory, Presence.Optional, 120);
        ContractRules.Text(failures, "production_order_reference", body.ProductionOrderReference, Presence.Optional, 80);
        ContractRules.OneOf(failures, "sampling_method", body.SamplingMethod, Presence.Optional, QmcVocabulary.SamplingMethods);
        ContractRules.Text(failures, "aql_level", body.AqlLevel, Presence.Optional, 20);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, 5000);
        if (string.Equals(body.SamplingMethod.Value, "aql", StringComparison.Ordinal) && string.IsNullOrWhiteSpace(body.AqlLevel.Value))
        {
            ContractRules.Add(failures, "aql_level", "The aql level field is required when sampling method is aql.");
        }

        if (string.Equals(body.SamplingMethod.Value, "fixed", StringComparison.Ordinal) && body.SampleSize.Value is null)
        {
            ContractRules.Add(failures, "sample_size", "The sample size field is required when sampling method is fixed.");
        }

        if (body.SampleSize.Value is < 1 or > 1_000_000)
        {
            ContractRules.Add(failures, "sample_size", "The sample size field must be between 1 and 1000000.");
        }

        CheckItems(failures, body, creating);
    }

    /// <summary>Checks that the product of the plan exists.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckReferencesAsync(ICollection<ValidationFailure> failures, InspectionPlanFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckReferencesCoreAsync(failures, body, cancellationToken);
    }

    private static void CheckItems(ICollection<ValidationFailure> failures, InspectionPlanFields body, bool creating)
    {
        if (!body.Items.HasValue && !creating)
        {
            return;
        }

        if (body.Items.Value is not { Count: > 0 } items)
        {
            ContractRules.Add(failures, "items", "The items field is required.");
            return;
        }

        if (items.Count > MaxItems)
        {
            ContractRules.Add(failures, "items", "The items field must not have more than 200 items.");
            return;
        }

        var codes = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < items.Count; index++)
        {
            var prefix = "items." + index.ToString(CultureInfo.InvariantCulture) + ".";
            CheckItem(failures, items[index], prefix);
            if (items[index].CharacteristicCode is { } code && !codes.Add(code))
            {
                ContractRules.Add(failures, prefix + "characteristic_code", "The characteristic code field has a duplicate value.");
            }
        }
    }

    private static void CheckItem(ICollection<ValidationFailure> failures, InspectionPlanItemInput item, string prefix)
    {
        Text(failures, prefix + "characteristic_code", item.CharacteristicCode, required: true, 60);
        Text(failures, prefix + "name", item.Name, required: true, 200);
        Text(failures, prefix + "unit", item.Unit, required: false, 20);
        Text(failures, prefix + "instrument_type", item.InstrumentType, required: false, 80);
        Text(failures, prefix + "notes", item.Notes, required: false, 2000);
        if (item.InspectionType is null || !QmcVocabulary.CharacteristicTypes.Contains(item.InspectionType, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, prefix + "inspection_type", "The selected inspection type is invalid.");
        }

        if (item.Severity is not null && !QmcVocabulary.Severities.Contains(item.Severity, StringComparer.Ordinal))
        {
            ContractRules.Add(failures, prefix + "severity", "The selected severity is invalid.");
        }

        if (item.WarningMarginPct is < 0m or > 100m)
        {
            ContractRules.Add(failures, prefix + "warning_margin_pct", "The warning margin pct field must be between 0 and 100.");
        }

        if (item.SortOrder < 0)
        {
            ContractRules.Add(failures, prefix + "sort_order", "The sort order field must be at least 0.");
        }

        if (item.MaxDefects < 0)
        {
            ContractRules.Add(failures, prefix + "max_defects", "The max defects field must be at least 0.");
        }

        CheckLimits(failures, item, prefix);
    }

    private static void CheckLimits(ICollection<ValidationFailure> failures, InspectionPlanItemInput item, string prefix)
    {
        foreach (var (name, value) in new[] { ("nominal", item.Nominal), ("lsl", item.Lsl), ("usl", item.Usl) })
        {
            if (value is { } number && Math.Abs(number) > Bound)
            {
                ContractRules.Add(failures, prefix + name, $"The {name} field is out of range.");
            }
        }

        if (!string.Equals(item.InspectionType, QmcVocabulary.Quantitative, StringComparison.Ordinal))
        {
            return;
        }

        if (item.Lsl is null && item.Usl is null)
        {
            ContractRules.Add(failures, prefix + "lsl", "A quantitative characteristic needs at least one tolerance limit.");
            return;
        }

        var ordered = new[] { item.Lsl, item.Nominal, item.Usl }.OfType<decimal>().ToList();
        if (ordered.Zip(ordered.Skip(1)).Any(pair => pair.First > pair.Second))
        {
            ContractRules.Add(failures, prefix + "nominal", "The limits must satisfy lsl <= nominal <= usl.");
        }
    }

    private static void Text(ICollection<ValidationFailure> failures, string field, string? value, bool required, int maxLength)
    {
        if (required && string.IsNullOrWhiteSpace(value))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
        }
        else if (value?.Length > maxLength)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {maxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private async Task CheckReferencesCoreAsync(ICollection<ValidationFailure> failures, InspectionPlanFields body, CancellationToken cancellationToken)
    {
        if (body.ItemId.Value is { } item && !await products.AnyAsync(x => x.Id == item, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "item_id", "The selected item id is invalid.");
        }
    }
}
