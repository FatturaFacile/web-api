// <copyright file="ListSmartLinesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Validates the filters of the workbench.</summary>
public sealed class ListSmartLinesQueryValidator : AbstractValidator<ListSmartLinesQuery>
{
    private const int MaxSearch = 100;

    private static readonly string[] States = ["open", "reconciled", "all"];

    private static readonly string[] Directions = ["credit", "debit"];

    /// <summary>Initializes a new instance of the <see cref="ListSmartLinesQueryValidator"/> class.</summary>
    public ListSmartLinesQueryValidator()
    {
        _ = RuleFor(q => q.Status).Must(s => s is null || States.Contains(s, StringComparer.Ordinal)).WithMessage("The status is open, reconciled or all.").OverridePropertyName("status");
        _ = RuleFor(q => q.Direction).Must(d => d is null || Directions.Contains(d, StringComparer.Ordinal)).WithMessage("The direction is credit or debit.").OverridePropertyName("direction");
        _ = RuleFor(q => q.Search).MaximumLength(MaxSearch).OverridePropertyName("search");
        _ = RuleFor(q => q.MinConfidence).InclusiveBetween(0, 100).OverridePropertyName("min_confidence");
    }
}
