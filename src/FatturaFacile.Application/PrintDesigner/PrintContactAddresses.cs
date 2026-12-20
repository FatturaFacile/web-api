// <copyright file="PrintContactAddresses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Picks the address that is printed for a customer.</summary>
public static class PrintContactAddresses
{
    /// <summary>Picks the billing address, then the default one, then the first.</summary>
    /// <param name="addresses">The addresses of the customer.</param>
    /// <returns>The address, or <see langword="null"/> when the customer has none.</returns>
    public static ContactAddress? Pick(IEnumerable<ContactAddress> addresses)
    {
        ArgumentNullException.ThrowIfNull(addresses);
        return addresses
            .OrderByDescending(address => string.Equals(address.Type, ContactAddressTypes.Billing, StringComparison.Ordinal))
            .ThenByDescending(address => address.IsDefault)
            .ThenBy(address => address.Id)
            .FirstOrDefault();
    }
}
