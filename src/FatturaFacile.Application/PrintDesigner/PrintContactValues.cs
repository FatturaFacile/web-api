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
    public static void Apply(IDictionary<string, string> values, Contact? contact)
    {
        ArgumentNullException.ThrowIfNull(values);
        values["Document.Customer.Name"] = contact?.DisplayName ?? string.Empty;
        values["Document.Customer.VatNumber"] = contact?.VatNumber ?? string.Empty;
        values["Document.Customer.TaxCode"] = contact?.FiscalCode ?? string.Empty;
        values["Document.Customer.SdiCode"] = contact?.SdiCode ?? string.Empty;
        values["Document.Customer.Pec"] = contact?.Pec ?? string.Empty;
        values["Document.Customer.Email"] = contact?.Email ?? string.Empty;
        values["Document.Customer.Country"] = contact?.Country ?? string.Empty;
    }
}
