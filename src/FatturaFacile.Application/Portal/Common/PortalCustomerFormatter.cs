// <copyright file="PortalCustomerFormatter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Formats customer contact summary fields for customer portal responses.
/// </summary>
public static class PortalCustomerFormatter
{
    /// <summary>Builds the display name of a customer contact.</summary>
    /// <param name="contact">The contact.</param>
    /// <returns>The company name or full personal name.</returns>
    public static string DisplayName(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return !string.IsNullOrWhiteSpace(contact.CompanyName)
            ? contact.CompanyName
            : $"{contact.FirstName ?? string.Empty} {contact.LastName ?? string.Empty}".Trim();
    }

    /// <summary>Builds the <see cref="PortalCustomerDto"/> summary for a contact.</summary>
    /// <param name="contact">The contact.</param>
    /// <returns>The customer summary DTO.</returns>
    public static PortalCustomerDto ToDto(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return new PortalCustomerDto(contact.Id, DisplayName(contact), contact.Email);
    }
}
