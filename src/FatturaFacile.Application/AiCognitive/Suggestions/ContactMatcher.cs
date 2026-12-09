// <copyright file="ContactMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiCognitive.Suggestions;

/// <summary>
/// Finds the contact of the tenant an extracted customer or supplier most likely is (Laravel "ContactMatcher"): an exact e-mail or
/// VAT number is almost certain, an exact company name is probable. Anything weaker is not guessed: the reviewer picks the contact.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="executor">The query executor.</param>
public sealed partial class ContactMatcher(IRepository<Contact> contacts, IQueryExecutor executor)
{
    [GeneratedRegex(@"[\s.\-]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex VatSeparators { get; }

    /// <summary>Looks for the contact.</summary>
    /// <param name="email">The e-mail address.</param>
    /// <param name="vatNumber">The VAT number.</param>
    /// <param name="companyName">The company name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The match, or <see langword="null"/> when no contact is certain enough.</returns>
    public async Task<ContactMatch?> FindAsync(string? email, string? vatNumber, string? companyName, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(email))
        {
            var lowered = email.Trim().ToLowerInvariant();
            if (await FirstAsync(c => c.Email != null && c.Email.ToLowerInvariant() == lowered, cancellationToken).ConfigureAwait(false) is { } byEmail)
            {
                return new ContactMatch(byEmail, 1.0m, "email");
            }
        }

        if (!string.IsNullOrEmpty(vatNumber))
        {
            var normalized = VatSeparators.Replace(vatNumber, string.Empty).ToUpperInvariant();
            var candidates = await executor
                .ToListAsync(contacts.Query().Where(c => c.VatNumber != null).Select(c => new { c.Id, c.VatNumber }), cancellationToken)
                .ConfigureAwait(false);
            var byVat = candidates.FirstOrDefault(c => string.Equals(VatSeparators.Replace(c.VatNumber!, string.Empty).ToUpperInvariant(), normalized, StringComparison.Ordinal));
            if (byVat is not null)
            {
                return new ContactMatch(byVat.Id, 0.98m, "vat_number");
            }
        }

        if (!string.IsNullOrWhiteSpace(companyName))
        {
            var lowered = companyName.Trim().ToLowerInvariant();
            if (await FirstAsync(c => c.CompanyName != null && c.CompanyName.ToLowerInvariant() == lowered, cancellationToken).ConfigureAwait(false) is { } byName)
            {
                return new ContactMatch(byName, 0.85m, "company_name");
            }
        }

        return null;
    }

    private async Task<Guid?> FirstAsync(Expression<Func<Contact, bool>> predicate, CancellationToken cancellationToken)
    {
        var ids = await executor.ToListAsync(contacts.Query().Where(predicate).Select(c => c.Id).Take(1), cancellationToken).ConfigureAwait(false);
        return ids.Count == 0 ? null : ids[0];
    }
}
