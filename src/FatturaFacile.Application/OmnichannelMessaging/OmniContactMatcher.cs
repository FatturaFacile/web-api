// <copyright file="OmniContactMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Finds the contact of a number. Stored numbers are free text, so the last digits are matched and then confirmed.</summary>
/// <param name="contacts">The contacts.</param>
public sealed class OmniContactMatcher(IRepository<Contact> contacts)
{
    private const int KeyLength = 7;

    /// <summary>Gets the contact of a number.</summary>
    /// <param name="phoneE164">The normalized number.</param>
    /// <param name="country">The company country.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contact, or null.</returns>
    public Task<Contact?> FindAsync(string phoneE164, string country, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(phoneE164);
        return FindCoreAsync(phoneE164, country, cancellationToken);
    }

    private async Task<Contact?> FindCoreAsync(string phoneE164, string country, CancellationToken cancellationToken)
    {
        var key = phoneE164.Length > KeyLength ? phoneE164[^KeyLength..] : phoneE164.TrimStart('+');
        var candidates = await contacts.ListAsync(
            c => c.Phone != null && c.Phone.Replace(" ", string.Empty).Replace("-", string.Empty).Replace(".", string.Empty).Replace("(", string.Empty).Replace(")", string.Empty).Replace("/", string.Empty).EndsWith(key),
            cancellationToken).ConfigureAwait(false);
        return candidates.FirstOrDefault(c => string.Equals(OmniPhoneNumbers.Normalize(c.Phone, country), phoneE164, StringComparison.Ordinal));
    }
}
