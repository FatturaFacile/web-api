// <copyright file="ListDockBookingsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="ListDockBookingsQuery"/> (the filters of the appointment list).</summary>
public sealed class ListDockBookingsQueryValidator : AbstractValidator<ListDockBookingsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDockBookingsQueryValidator"/> class.</summary>
    public ListDockBookingsQueryValidator()
    {
        _ = RuleFor(q => q.DateFrom).Must(DockFilterRules.IsDay).OverridePropertyName("date_from");
        _ = RuleFor(q => q.DateTo).Must(DockFilterRules.IsDay).OverridePropertyName("date_to");
        _ = RuleFor(q => q.DateTo).Must((q, to) => DockFilterRules.InOrder(q.DateFrom, to)).OverridePropertyName("date_to");
        _ = RuleFor(q => q.Status).Must(s => string.IsNullOrEmpty(s) || DockStatuses.All.Contains(s, StringComparer.Ordinal)).OverridePropertyName("status");
        _ = RuleFor(q => q.Search).MaximumLength(100).OverridePropertyName("search");
        _ = RuleFor(q => q.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 200).OverridePropertyName("per_page");
    }
}
