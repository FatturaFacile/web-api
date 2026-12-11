// <copyright file="WarrantyAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Builds the views of warranties with the names of their products and customers and the validity today.
/// </summary>
/// <param name="products">The products.</param>
/// <param name="contacts">The customers.</param>
/// <param name="clock">The clock.</param>
public sealed class WarrantyAssembler(IRepository<CatalogProduct> products, IRepository<Contact> contacts, IDateTimeProvider clock)
{
    /// <summary>
    /// Gets the name of a customer: the company name, else the first and last names.
    /// </summary>
    /// <param name="contact">The customer, if it was found.</param>
    /// <returns>The name, or <see langword="null"/> without a customer.</returns>
    public static string? CustomerName(Contact? contact)
    {
        if (contact is null)
        {
            return null;
        }

        var person = string.Join(' ', new[] { contact.FirstName, contact.LastName }.Where(part => !string.IsNullOrWhiteSpace(part)));
        return string.IsNullOrWhiteSpace(contact.CompanyName) ? person : contact.CompanyName;
    }

    /// <summary>
    /// Gets today, the date the validity of a warranty is checked on by default.
    /// </summary>
    /// <returns>Today, in UTC.</returns>
    public DateOnly Today() => DateOnly.FromDateTime(clock.UtcNow);

    /// <summary>
    /// Builds the views of warranties, in the order given.
    /// </summary>
    /// <param name="warranties">The warranties.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<WarrantyDto>> BuildAsync(IReadOnlyCollection<Warranty> warranties, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warranties);
        return BuildCoreAsync(warranties, cancellationToken);
    }

    private async Task<IReadOnlyList<WarrantyDto>> BuildCoreAsync(IReadOnlyCollection<Warranty> warranties, CancellationToken cancellationToken)
    {
        var productIds = warranties.Select(w => w.ProductId).Distinct().ToList();
        var contactIds = warranties.Select(w => w.ContactId).Distinct().ToList();
        var productRows = (await products.ListAsync(p => productIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var contactRows = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var today = Today();
        return
        [
            .. warranties.Select(w =>
            {
                _ = productRows.TryGetValue(w.ProductId, out var product);
                _ = contactRows.TryGetValue(w.ContactId, out var contact);
                return new WarrantyDto(
                    w.Id,
                    w.ProductId,
                    product?.Name,
                    product?.Sku,
                    w.ContactId,
                    CustomerName(contact),
                    w.InvoiceId,
                    w.SerialNumber,
                    w.LotNumber,
                    w.StartsOn,
                    w.EndsOn,
                    w.CoverageType,
                    w.CoverageTerms,
                    w.Status,
                    w.VoidReason,
                    WarrantyValidityCalculator.Check(w, today),
                    w.CreatedAt,
                    w.UpdatedAt);
            }),
        ];
    }
}
