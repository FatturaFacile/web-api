// <copyright file="EbillUid.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// The Swiss UID in the notation the participant directory is asked with.
/// </summary>
public static class EbillUid
{
    /// <summary>
    /// Writes a UID as "CHE-123.456.789"; a tax suffix is dropped.
    /// </summary>
    /// <param name="value">The UID in any notation.</param>
    /// <returns>The canonical form, or <see langword="null"/> when the value is not a valid UID.</returns>
    public static string? Normalize(string? value)
    {
        var normalized = Contact.NormalizeIdentifier(value);
        return normalized is not null && Crm.FiscalIdentifiers.IsValidSwissUid(normalized)
            ? $"CHE-{normalized[3..6]}.{normalized[6..9]}.{normalized[9..12]}"
            : null;
    }
}
