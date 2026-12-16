// <copyright file="OverdueSelector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Checks that a customer and the open items chosen for a legal step belong together, fall under the right jurisdiction and are overdue.</summary>
/// <param name="contacts">The customers.</param>
/// <param name="items">The open items.</param>
/// <param name="jurisdictions">The jurisdiction resolver.</param>
public sealed class OverdueSelector(IRepository<Contact> contacts, IRepository<ReceivableOpenItem> items, DebtJurisdictionResolver jurisdictions)
{
    /// <summary>Selects the items.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="itemIds">The open items chosen.</param>
    /// <param name="asOf">The day the items must be overdue on.</param>
    /// <param name="jurisdiction">The jurisdiction the customer must fall under.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The customer and its items.</returns>
    public Task<OverdueSelection> SelectAsync(Guid customerId, IReadOnlyList<Guid> itemIds, DateOnly asOf, string jurisdiction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(itemIds);
        ArgumentNullException.ThrowIfNull(jurisdiction);
        return SelectCoreAsync(customerId, itemIds, asOf, jurisdiction, cancellationToken);
    }

    private async Task<OverdueSelection> SelectCoreAsync(Guid customerId, IReadOnlyList<Guid> itemIds, DateOnly asOf, string jurisdiction, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(customerId, cancellationToken).ConfigureAwait(false) ?? throw DebtCollectionErrors.CustomerNotFound();
        var companyCountry = await jurisdictions.CompanyCountryAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(DebtJurisdictionResolver.Of(contact.Country, companyCountry), jurisdiction, StringComparison.Ordinal))
        {
            throw string.Equals(jurisdiction, DebtJurisdictions.Switzerland, StringComparison.Ordinal) ? DebtLegalErrors.NotSwissDebtor() : DebtLegalErrors.NotItalianDebtor();
        }

        var wanted = itemIds.Distinct().ToList();
        var found = await items.ListAsync(i => wanted.Contains(i.Id) && i.CustomerId == customerId && i.OpenAmount > 0m && i.DueDate < asOf, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || found.Count != wanted.Count)
        {
            throw DebtLegalErrors.ItemNotOverdue();
        }

        var currency = found[0].Currency;
        return found.Any(i => !string.Equals(i.Currency, currency, StringComparison.Ordinal))
            ? throw DebtLegalErrors.MixedCurrency()
            : new OverdueSelection(contact, [.. found.OrderBy(i => i.DueDate).ThenBy(i => i.DocumentNumber, StringComparer.Ordinal)], currency);
    }
}
