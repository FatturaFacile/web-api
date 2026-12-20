// <copyright file="OcrVendorMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Finds the supplier of a document by the VAT number printed on it.</summary>
/// <param name="contacts">The contacts.</param>
public sealed class OcrVendorMatcher(IRepository<Contact> contacts)
{
    /// <summary>Removes everything but letters and digits.</summary>
    /// <param name="vatNumber">The VAT number.</param>
    /// <returns>The VAT number in capitals without punctuation.</returns>
    public static string Normalize(string vatNumber)
    {
        ArgumentNullException.ThrowIfNull(vatNumber);
        return string.Concat(vatNumber.Where(char.IsAsciiLetterOrDigit)).ToUpper(CultureInfo.InvariantCulture);
    }

    /// <summary>Finds the contact whose VAT number is the given one, whatever its punctuation.</summary>
    /// <param name="vatNumber">The VAT number read from the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contact, or <see langword="null"/> when none matches.</returns>
    public async Task<Guid?> FindAsync(string? vatNumber, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(vatNumber))
        {
            return null;
        }

        var plain = Normalize(vatNumber);
        var spellings = new[] { vatNumber.Trim(), plain };
        var found = await contacts.ListAsync(c => c.VatNumber != null && spellings.Contains(c.VatNumber), cancellationToken).ConfigureAwait(false);
        return found.OrderBy(c => c.Id).Select(c => (Guid?)c.Id).FirstOrDefault();
    }

    /// <summary>Requires the supplier a reviewer chose to be a contact of the company.</summary>
    /// <param name="vendorId">The supplier, when one was chosen.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="RequestValidationException">The contact does not exist.</exception>
    public async Task RequireExistsAsync(Guid? vendorId, CancellationToken cancellationToken)
    {
        if (vendorId is { } id && !await contacts.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
            {
                ["vendor_id"] = ["The selected vendor id is invalid."],
            });
        }
    }
}
