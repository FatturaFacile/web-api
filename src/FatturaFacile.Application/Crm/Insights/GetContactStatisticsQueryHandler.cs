// <copyright file="GetContactStatisticsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Handles <see cref="GetContactStatisticsQuery"/>.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="ledger">The receivables ledger.</param>
public sealed class GetContactStatisticsQueryHandler(IRepository<Contact> contacts, IContactLedger ledger)
    : IRequestHandler<GetContactStatisticsQuery, ContactStatisticsDto>
{
    /// <inheritdoc/>
    public Task<ContactStatisticsDto> Handle(GetContactStatisticsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.ContactId, cancellationToken);
    }

    private async Task<ContactStatisticsDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!await contacts.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(Contact), id);
        }

        var totals = await ledger.GetTotalsAsync([id], cancellationToken).ConfigureAwait(false);
        return new ContactStatisticsDto(id, totals);
    }
}
