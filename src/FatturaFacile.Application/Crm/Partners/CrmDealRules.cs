// <copyright file="CrmDealRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Rules of the deal registrations.</summary>
public static class CrmDealRules
{
    /// <summary>Normalizes a customer name so that spellings of the same customer match.</summary>
    /// <param name="name">The name.</param>
    /// <returns>Its letters and digits in one case.</returns>
    public static string CustomerKey(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return new string([.. name.Where(char.IsLetterOrDigit).Select(char.ToUpperInvariant)]);
    }
}
