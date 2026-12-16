// <copyright file="CustomerNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>Names a customer on a notice or in the proposal.</summary>
public static class CustomerNames
{
    /// <summary>Gets the company name of the customer, else the name of the person, else a dash.</summary>
    /// <param name="contact">The customer.</param>
    /// <returns>The name.</returns>
    public static string Of(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        var name = contact.DisplayName.Trim();
        return name.Length > 0 ? name : "-";
    }
}
