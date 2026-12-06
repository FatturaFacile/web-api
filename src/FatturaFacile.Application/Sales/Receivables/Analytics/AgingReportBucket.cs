// <copyright file="AgingReportBucket.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// The buckets of the receivables aging report (Laravel "SalesReportService": current, 1-30, 31-60, 61-90 and over 90 days
/// past due).
/// </summary>
public static class AgingReportBucket
{
    /// <summary>The installments that are not past due.</summary>
    public const string Current = "current";

    /// <summary>One to thirty days past due.</summary>
    public const string Days1To30 = "days_1_30";

    /// <summary>Thirty-one to sixty days past due.</summary>
    public const string Days31To60 = "days_31_60";

    /// <summary>Sixty-one to ninety days past due.</summary>
    public const string Days61To90 = "days_61_90";

    /// <summary>More than ninety days past due.</summary>
    public const string Over90 = "over_90";

    /// <summary>
    /// Gets the bucket of an installment.
    /// </summary>
    /// <param name="daysPastDue">The days past due; zero or less is not past due.</param>
    /// <returns>The bucket key.</returns>
    public static string Of(int daysPastDue) => daysPastDue switch
    {
        <= 0 => Current,
        <= 30 => Days1To30,
        <= 60 => Days31To60,
        <= 90 => Days61To90,
        _ => Over90,
    };
}
