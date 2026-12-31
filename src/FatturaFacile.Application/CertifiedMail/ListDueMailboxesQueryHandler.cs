// <copyright file="ListDueMailboxesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Handles <see cref="ListDueMailboxesQuery"/>.</summary>
/// <param name="accounts">The mailboxes.</param>
/// <param name="clock">The clock.</param>
public sealed class ListDueMailboxesQueryHandler(IRepository<CertifiedMailAccount> accounts, IDateTimeProvider clock)
    : IRequestHandler<ListDueMailboxesQuery, IReadOnlyList<Guid>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Guid>> Handle(ListDueMailboxesQuery request, CancellationToken cancellationToken)
    {
        var active = await accounts.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var due = active.Where(a => a.LastSyncAt is not { } last || last.AddMinutes(a.PollingIntervalMinutes) <= now);
        return due.Select(a => a.Id).ToList();
    }
}
