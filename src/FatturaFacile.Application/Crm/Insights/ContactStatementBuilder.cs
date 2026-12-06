// <copyright file="ContactStatementBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Builds the account statement of a contact from the receivables ledger.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="ledger">The receivables ledger.</param>
/// <param name="clock">The clock.</param>
public sealed class ContactStatementBuilder(IRepository<Contact> contacts, IContactLedger ledger, IDateTimeProvider clock)
{
    /// <summary>
    /// Builds the statement of a contact.
    /// </summary>
    /// <param name="contactId">The contact identifier.</param>
    /// <param name="asOf">The last day included; today when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    /// <exception cref="EntityNotFoundException">The contact does not exist in the active tenant.</exception>
    public async Task<ContactStatementDto> BuildAsync(Guid contactId, DateTime? asOf, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Contact), contactId);
        var date = (asOf ?? clock.UtcNow).Date;
        var lines = await ledger.GetStatementAsync(contactId, date, cancellationToken).ConfigureAwait(false);
        return new ContactStatementDto(
            new ContactSummaryDto(contact.Id, contact.DisplayName, contact.Type, contact.Country, contact.ParentId, contact.HierarchyType),
            contact.Email,
            date,
            lines,
            lines.Count == 0 ? 0m : lines[^1].Balance);
    }
}
