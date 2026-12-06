// <copyright file="PayableSupplierNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Reads the display names of suppliers.
/// </summary>
/// <param name="contacts">The suppliers.</param>
public sealed class PayableSupplierNames(IRepository<Contact> contacts)
{
    /// <summary>
    /// Gets the name a contact is shown with: the company name, else the first and last name.
    /// </summary>
    /// <param name="contact">The contact, or <see langword="null"/>.</param>
    /// <returns>The name; empty when there is no contact.</returns>
    public static string Of(Contact? contact)
    {
        var personal = $"{contact?.FirstName} {contact?.LastName}".Trim();
        var shown = string.IsNullOrEmpty(contact?.CompanyName) ? personal : contact.CompanyName;
        return contact is null ? string.Empty : shown;
    }

    /// <summary>
    /// Loads the suppliers of a set of identifiers.
    /// </summary>
    /// <param name="supplierIds">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contacts by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, Contact>> LoadAsync(IReadOnlyCollection<Guid> supplierIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplierIds);
        return LoadCoreAsync(supplierIds, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, Contact>> LoadCoreAsync(IReadOnlyCollection<Guid> supplierIds, CancellationToken cancellationToken)
    {
        if (supplierIds.Count == 0)
        {
            return new Dictionary<Guid, Contact>();
        }

        var ids = supplierIds.Distinct().ToList();
        return (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
    }
}
