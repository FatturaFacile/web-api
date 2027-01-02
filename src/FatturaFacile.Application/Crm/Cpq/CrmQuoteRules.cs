// <copyright file="CrmQuoteRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Rules of the quote configurations.</summary>
public static class CrmQuoteRules
{
    /// <summary>Fails unless the quote is a draft or was rejected.</summary>
    /// <param name="quote">The quote.</param>
    /// <exception cref="FieldRuleViolationException">The quote cannot be changed.</exception>
    public static void EnsureEditable(CrmQuoteConfiguration quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        if (quote.Status is not (CrmQuoteStatuses.Draft or CrmQuoteStatuses.Rejected))
        {
            throw new FieldRuleViolationException("crm_quote_not_editable", "status", "Only a draft or rejected quote can be changed, submitted or deleted.");
        }
    }

    /// <summary>Copies a computed price to a quote.</summary>
    /// <param name="quote">The quote.</param>
    /// <param name="price">The price.</param>
    public static void Apply(CrmQuoteConfiguration quote, CrmQuotePreviewDto price)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(price);
        quote.Quantity = price.Quantity;
        quote.UnitPrice = price.UnitPrice;
        quote.Currency = price.Currency;
        quote.RuleDiscountPercent = price.RuleDiscountPercent;
        quote.ExtraDiscountPercent = price.ExtraDiscountPercent;
        quote.DiscountPercent = price.DiscountPercent;
        quote.NetTotal = price.NetTotal;
        quote.RequiredApproverRole = price.RequiredApproverRole;
    }

    /// <summary>Gets the authority of a role: zero for a role that cannot approve.</summary>
    /// <param name="role">The role.</param>
    /// <returns>The rank.</returns>
    public static int Rank(string? role) => CrmApproverRoles.All.ToList().IndexOf(role ?? string.Empty) + 1;
}
