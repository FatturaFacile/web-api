// <copyright file="HrAnalyticsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The errors of the workforce analytics.</summary>
public static class HrAnalyticsErrors
{
    /// <summary>The range holds too many periods.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException RangeTooLong() =>
        new("hr_analytics_range_too_long", "from", "The range is too long: reduce it or use a coarser granularity.");
}
