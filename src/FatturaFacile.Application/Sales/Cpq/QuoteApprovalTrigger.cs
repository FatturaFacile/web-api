// <copyright file="QuoteApprovalTrigger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// A threshold of an approval tier that a quote breaches.
/// </summary>
/// <param name="Type">The threshold: "max_line_discount_percent", "max_global_discount_percent" or "min_margin_percent".</param>
/// <param name="Limit">The limit of the tier, with two decimals.</param>
/// <param name="Actual">The figure of the quote, with two decimals.</param>
public sealed record QuoteApprovalTrigger(string Type, string Limit, string Actual)
{
    /// <summary>
    /// The trigger of a line discount above the limit.
    /// </summary>
    public const string MaxLineDiscount = "max_line_discount_percent";

    /// <summary>
    /// The trigger of a global discount above the limit.
    /// </summary>
    public const string MaxGlobalDiscount = "max_global_discount_percent";

    /// <summary>
    /// The trigger of a margin below the limit.
    /// </summary>
    public const string MinMargin = "min_margin_percent";
}
