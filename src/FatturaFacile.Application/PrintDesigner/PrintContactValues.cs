// <copyright file="PrintContactValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Copies the customer of a document into the values of a preview.</summary>
public static class PrintContactValues
{
    /// <summary>Writes the Document.Customer.* values.</summary>
    /// <param name="values">The values of the preview.</param>
    /// <param name="contact">The customer, or <see langword="null"/> when it was deleted.</param>
    /// <param name="address">The billing address of the customer, if it has one.</param>
    public static void Apply(IDictionary<string, string> values, Contact? contact, ContactAddress? address)
    {
        ArgumentNullException.ThrowIfNull(values);
        values["Document.Customer.Address"] = address is null ? string.Empty : $"{address.Street} {address.HouseNumber}".Trim();
        values["Document.Customer.Zip"] = address?.PostalCode ?? string.Empty;
        values["Document.Customer.City"] = address?.City ?? string.Empty;
        values["Document.Customer.Name"] = contact?.DisplayName ?? string.Empty;
        values["Document.Customer.VatNumber"] = contact?.VatNumber ?? string.Empty;
        values["Document.Customer.TaxCode"] = contact?.FiscalCode ?? string.Empty;
        values["Document.Customer.SdiCode"] = contact?.SdiCode ?? string.Empty;
        values["Document.Customer.Pec"] = contact?.Pec ?? string.Empty;
        values["Document.Customer.Email"] = contact?.Email ?? string.Empty;
        values["Document.Customer.Country"] = contact?.Country ?? string.Empty;
    }
}
