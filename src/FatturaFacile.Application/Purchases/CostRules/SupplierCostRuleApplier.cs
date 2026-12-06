// <copyright file="SupplierCostRuleApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.CostRules;

/// <summary>
/// Applies the cost rules of the supplier to a received document (Laravel "SupplierCostRuleApplier"). A rule with a keyword
/// found in the line wins over the rule without keyword; among keywords, the longest wins. Lines no rule reaches keep the
/// default cost account.
/// </summary>
/// <param name="rules">The rule repository.</param>
public sealed class SupplierCostRuleApplier(IRepository<SupplierCostRule> rules)
{
    /// <summary>
    /// Assigns the cost accounts of the matching rules to the lines and to the document; nothing is saved.
    /// </summary>
    /// <param name="invoice">The tracked document.</param>
    /// <param name="lines">The tracked lines of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the accounts are assigned.</returns>
    public Task ApplyAsync(PassiveInvoice invoice, IReadOnlyCollection<PassiveInvoiceLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(lines);
        return ApplyCoreAsync(invoice, lines, cancellationToken);
    }

    private async Task ApplyCoreAsync(PassiveInvoice invoice, IReadOnlyCollection<PassiveInvoiceLine> lines, CancellationToken cancellationToken)
    {
        var supplierRules = await rules.ListAsync(r => r.SupplierId == invoice.SupplierId, cancellationToken).ConfigureAwait(false);
        if (supplierRules.Count == 0)
        {
            return;
        }

        var generic = supplierRules.FirstOrDefault(r => r.Keyword is null);
        var keywords = supplierRules.Where(r => r.Keyword is not null).OrderByDescending(r => r.Keyword!.Length).ToList();
        foreach (var line in lines)
        {
            var rule = keywords.Find(r => line.Description.Contains(r.Keyword!, StringComparison.OrdinalIgnoreCase)) ?? generic;
            if (rule is not null)
            {
                line.SetCostAccount(rule.CostAccountId, PassiveInvoiceStatuses.CostSourceRule);
            }
        }

        if (generic is not null)
        {
            invoice.SetCostAccount(generic.CostAccountId, PassiveInvoiceStatuses.CostSourceRule);
        }
    }
}
