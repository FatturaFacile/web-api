// <copyright file="ImportedContactFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.DataExport;

/// <summary>Creates the contact of a validated import row.</summary>
public static class ImportedContactFactory
{
    /// <summary>Creates the contact.</summary>
    /// <param name="values">The row.</param>
    /// <returns>The contact.</returns>
    public static Contact Create(ImportedContact values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var contact = new Contact(values.Type, values.Country);
        contact.SetLegalProfile(values.CompanyName is null ? LegalTypes.Person : LegalTypes.Company, values.CompanyName, values.FirstName, values.LastName);
        contact.SetChannels(values.Email, values.Phone);
        contact.SetFiscalIdentifiers(values.VatNumber, values.FiscalCode, uidNumber: null, eoriNumber: null);
        contact.SetInvoicing(values.SdiCode, values.Pec, defaultIncoterm: null);
        return contact;
    }
}
