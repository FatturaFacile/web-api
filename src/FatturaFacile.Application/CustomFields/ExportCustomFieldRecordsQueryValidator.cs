// <copyright file="ExportCustomFieldRecordsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Checks the parameters of an export.</summary>
public sealed partial class ExportCustomFieldRecordsQueryValidator : CustomFieldValidator<ExportCustomFieldRecordsQuery>
{
    private const int MaxColumns = 100;
    private const int MaxIds = 5000;
    private const int MaxFilters = 20;

    private static readonly string[] Formats = [string.Empty, "csv", "xlsx"];

    /// <summary>Initializes a new instance of the <see cref="ExportCustomFieldRecordsQueryValidator"/> class.</summary>
    /// <param name="texts">The texts.</param>
    public ExportCustomFieldRecordsQueryValidator(CustomFieldTexts texts)
        : base(texts)
    {
        Check("format", q => Formats.Contains(q.Format ?? string.Empty, StringComparer.Ordinal) ? null : "in");
        Check("columns", q => q.Columns.Count > MaxColumns ? "max" : null);
        Check("ids", q => q.Ids.Count > MaxIds ? "max" : null);
        Check("cf_sort", q => q.Filters.Sort is null || SortPattern.IsMatch(q.Filters.Sort) ? null : "regex");
        Check("cf_filter", q => FilterRule(q.Filters));
        CheckEach(q => q.Columns
            .Select((column, index) => (Path: "columns." + index.ToString(CultureInfo.InvariantCulture), Rule: "regex", Value: column))
            .Where(c => !ColumnPattern.IsMatch(c.Value))
            .Select(c => (c.Path, c.Rule)));
        CheckEach(q => q.Ids
            .Select((id, index) => (Path: "ids." + index.ToString(CultureInfo.InvariantCulture), Rule: "uuid", Value: id))
            .Where(c => !Guid.TryParse(c.Value, out _))
            .Select(c => (c.Path, c.Rule)));
        _ = RuleFor(q => q.Filters).CustomAsync(async (filters, context, cancellationToken) =>
        {
            if (filters.HasUnknownOperator)
            {
                context.AddFailure(
                    "cf_filter",
                    await texts.ErrorAsync(new CustomFieldProblem("cf_filter", "filter_operator"), cancellationToken).ConfigureAwait(false));
            }
        });
    }

    [GeneratedRegex(@"^(?:cf\.)?[a-z][a-z0-9_]{0,62}\z", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ColumnPattern { get; }

    [GeneratedRegex(@"^-?[a-z][a-z0-9_]{0,62}\z", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SortPattern { get; }

    private static string? FilterRule(CustomFieldListQuery filters)
    {
        var tooMany = filters.Conditions.Count > MaxFilters ? "max" : null;
        return filters.HasScalarFilter ? "array" : tooMany;
    }
}
