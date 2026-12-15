// <copyright file="ScorecardFactorSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The sources a scorecard factor takes its 0-100 sub-score from (Laravel "CreditScorecardFactor::Sources").</summary>
public static class ScorecardFactorSources
{
    /// <summary>The share of the exposure that is overdue.</summary>
    public const string OverdueRatio = "overdue_ratio";

    /// <summary>The days overdue of the oldest open invoice.</summary>
    public const string MaxDaysOverdue = "max_days_overdue";

    /// <summary>The use of the credit limit.</summary>
    public const string LimitUtilisation = "limit_utilisation";

    /// <summary>The months since the first invoice of the customer.</summary>
    public const string RelationshipMonths = "relationship_months";

    /// <summary>A value entered by the analyst when scoring.</summary>
    public const string Manual = "manual";

    /// <summary>Gets every source.</summary>
    public static IReadOnlyList<string> All { get; } = [OverdueRatio, MaxDaysOverdue, LimitUtilisation, RelationshipMonths, Manual];
}
