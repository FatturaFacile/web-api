// <copyright file="ListDwellRecordsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="ListDwellRecordsQuery"/> (the filters of the dwell records).</summary>
public sealed class ListDwellRecordsQueryValidator : AbstractValidator<ListDwellRecordsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDwellRecordsQueryValidator"/> class.</summary>
    public ListDwellRecordsQueryValidator()
    {
        _ = RuleFor(q => q.DateFrom).Must(DockFilterRules.IsDay).OverridePropertyName("date_from");
        _ = RuleFor(q => q.DateTo).Must(DockFilterRules.IsDay).OverridePropertyName("date_to");
        _ = RuleFor(q => q.DateTo).Must((q, to) => DockFilterRules.InOrder(q.DateFrom, to)).OverridePropertyName("date_to");
        _ = RuleFor(q => q.Carrier).MaximumLength(160).OverridePropertyName("carrier");
        _ = RuleFor(q => q.Liability).Must(l => string.IsNullOrEmpty(l) || DockStatuses.Liabilities.Contains(l, StringComparer.Ordinal)).OverridePropertyName("liability");
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 200).OverridePropertyName("per_page");
    }
}
