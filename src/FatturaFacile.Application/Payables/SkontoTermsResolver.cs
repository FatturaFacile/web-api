// <copyright file="SkontoTermsResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Finds the cash-discount terms of an open item, in this order: the terms set on the document itself, the active agreement with
/// the supplier valid on the document date, and the payment term of the supplier contact (discount percent within discount
/// days). An item with none of them has no discount.
/// </summary>
/// <param name="agreements">The agreements with the suppliers.</param>
/// <param name="contacts">The suppliers.</param>
/// <param name="paymentTerms">The payment terms.</param>
public sealed class SkontoTermsResolver(
    IRepository<PayableSupplierTerm> agreements,
    IRepository<Contact> contacts,
    IRepository<PaymentTerm> paymentTerms)
{
    /// <summary>
    /// Resolves the terms of a set of items.
    /// </summary>
    /// <param name="forItems">The items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The terms by item; an item without terms maps to <see langword="null"/>.</returns>
    public Task<IReadOnlyDictionary<Guid, SkontoTerms?>> ForItemsAsync(IReadOnlyCollection<PayableOpenItem> forItems, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(forItems);
        return ForItemsCoreAsync(forItems, cancellationToken);
    }

    private static SkontoTerms? Resolve(PayableOpenItem item, IEnumerable<PayableSupplierTerm> agreementsOfSupplier, PaymentTerm? paymentTerm)
    {
        if (item.SkontoPercentage is { } percentage && item.SkontoDays is { } days)
        {
            var overridden = new SkontoTerms(percentage, days, NetDays: null, SkontoSources.Document);
            return overridden.IsUsable ? overridden : null;
        }

        var agreement = agreementsOfSupplier.FirstOrDefault(a => a.AppliesOn(item.DocumentDate));
        var fromAgreement = agreement is null
            ? null
            : new SkontoTerms(agreement.SkontoPercentage, agreement.SkontoDays, agreement.NetDays, SkontoSources.SupplierAgreement);
        return fromAgreement ?? FromPaymentTerm(paymentTerm);
    }

    private static SkontoTerms? FromPaymentTerm(PaymentTerm? paymentTerm)
    {
        if (paymentTerm is not { DiscountDays: > 0, DiscountPercent: > 0m })
        {
            return null;
        }

        int? netDays = paymentTerm.Days > 0 ? paymentTerm.Days : null;
        return new SkontoTerms(paymentTerm.DiscountPercent.Value, paymentTerm.DiscountDays.Value, netDays, SkontoSources.PaymentTerm);
    }

    private async Task<IReadOnlyDictionary<Guid, SkontoTerms?>> ForItemsCoreAsync(IReadOnlyCollection<PayableOpenItem> forItems, CancellationToken cancellationToken)
    {
        var resolved = new Dictionary<Guid, SkontoTerms?>();
        if (forItems.Count == 0)
        {
            return resolved;
        }

        var supplierIds = forItems.Select(i => i.SupplierId).Distinct().ToList();
        var active = (await agreements.ListAsync(a => supplierIds.Contains(a.SupplierId) && a.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(a => a.ValidFrom)
            .ThenByDescending(a => a.CreatedAt)
            .ToLookup(a => a.SupplierId);
        var termIds = (await contacts.ListAsync(c => supplierIds.Contains(c.Id) && c.PaymentTermId != null, cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.PaymentTermId!.Value);
        var wanted = termIds.Values.Distinct().ToList();
        var byId = wanted.Count == 0
            ? []
            : (await paymentTerms.ListAsync(t => wanted.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        foreach (var item in forItems)
        {
            var term = termIds.TryGetValue(item.SupplierId, out var termId) ? byId.GetValueOrDefault(termId) : null;
            resolved[item.Id] = Resolve(item, active[item.SupplierId], term);
        }

        return resolved;
    }
}
