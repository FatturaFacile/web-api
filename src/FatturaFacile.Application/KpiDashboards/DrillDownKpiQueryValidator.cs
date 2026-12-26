// <copyright file="DrillDownKpiQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Validates <see cref="DrillDownKpiQuery"/>.</summary>
public sealed partial class DrillDownKpiQueryValidator : AbstractValidator<DrillDownKpiQuery>
{
    private const int MaxPerPage = 100;

    private static readonly string[] Sides = ["receivable", "payable"];
    private static readonly string[] Outcomes = ["won", "lost"];

    /// <summary>Initializes a new instance of the <see cref="DrillDownKpiQueryValidator"/> class.</summary>
    public DrillDownKpiQueryValidator()
    {
        _ = RuleFor(q => q.Filter).SetValidator(new KpiFilterInputValidator()).OverridePropertyName(string.Empty);
        _ = RuleFor(q => q.Segment.Period).Must(p => p is null || MonthPattern.IsMatch(p))
            .OverridePropertyName("period").WithMessage("The period field must match the format Y-m.");
        _ = RuleFor(q => q.Segment.Bucket).Must(v => v is null || KpiVocabulary.Buckets.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("bucket").WithMessage("The selected bucket is invalid.");
        _ = RuleFor(q => q.Segment.Side).Must(v => v is null || Sides.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("side").WithMessage("The selected side is invalid.");
        _ = RuleFor(q => q.Segment.Outcome).Must(v => v is null || Outcomes.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("outcome").WithMessage("The selected outcome is invalid.");
        _ = RuleFor(q => q.Segment.StageId).Must(IsUuid).OverridePropertyName("stage_id").WithMessage("The stage id field must be a valid UUID.");
        _ = RuleFor(q => q.Segment.ContactId).Must(IsUuid).OverridePropertyName("contact_id").WithMessage("The contact id field must be a valid UUID.");
        _ = RuleFor(q => q.Segment.ProductId).Must(IsUuid).OverridePropertyName("product_id").WithMessage("The product id field must be a valid UUID.");
        _ = RuleFor(q => q.Segment.TeamId).Must(IsUuid).OverridePropertyName("team_id").WithMessage("The team id field must be a valid UUID.");
        _ = RuleFor(q => q.Page).Must(v => v is null or >= 1).OverridePropertyName("page").WithMessage("The page field must be at least 1.");
        _ = RuleFor(q => q.PerPage).Must(v => v is null or (>= 1 and <= MaxPerPage))
            .OverridePropertyName("per_page").WithMessage("The per page field must be between 1 and 100.");
        _ = RuleFor(q => q.Export).Must(v => v is null || string.Equals(v, "csv", StringComparison.Ordinal)).OverridePropertyName("export").WithMessage("The selected export is invalid.");
    }

    [GeneratedRegex("^\\d{4}-(0[1-9]|1[0-2])$", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MonthPattern { get; }

    private static bool IsUuid(string? value) => value is null || Guid.TryParse(value, out _);
}
