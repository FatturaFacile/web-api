// <copyright file="PosCustomerRows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Builds the customer row of the tills.</summary>
public static class PosCustomerRows
{
    /// <summary>Builds the row.</summary>
    /// <param name="contact">The contact.</param>
    /// <returns>The row.</returns>
    public static PosCustomerDto From(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return new PosCustomerDto
        {
            Id = contact.Id,
            DisplayName = contact.DisplayName,
            VatNumber = contact.VatNumber,
            FiscalCode = contact.FiscalCode,
            SdiCode = contact.SdiCode,
            Pec = contact.Pec,
            UidNumber = contact.UidNumber,
            Country = contact.Country,
            Email = contact.Email,
            PriceListId = contact.PriceListId,
        };
    }
}
