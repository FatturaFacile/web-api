// <copyright file="EbillInvoiceData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// Everything an eBill is built from.
/// </summary>
/// <param name="Invoice">The invoice.</param>
/// <param name="Items">Its lines, in order.</param>
/// <param name="Tenant">The biller.</param>
/// <param name="Contact">The recipient.</param>
/// <param name="Address">The billing address of the recipient.</param>
public sealed record EbillInvoiceData(
    Invoice Invoice,
    IReadOnlyList<InvoiceItem> Items,
    Tenant? Tenant,
    Contact? Contact,
    ContactAddress? Address)
{
    /// <summary>
    /// Gets the name of a contact: the company, or the first and last name.
    /// </summary>
    /// <param name="contact">The contact.</param>
    /// <returns>The name, possibly empty.</returns>
    public static string DisplayName(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        var company = contact.CompanyName?.Trim() ?? string.Empty;
        return company.Length > 0 ? company : $"{contact.FirstName?.Trim()} {contact.LastName?.Trim()}".Trim();
    }
}
