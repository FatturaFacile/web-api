// <copyright file="ExpireSddMandatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>Expires the stale mandates.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="store">The mandate reader and log.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class ExpireSddMandatesCommandHandler(IRepository<SddMandate> mandates, SddMandateStore store, IUnitOfWork unitOfWork, TimeProvider time) : IRequestHandler<ExpireSddMandatesCommand, SddExpiryDto>
{
    /// <inheritdoc/>
    public Task<SddExpiryDto> Handle(ExpireSddMandatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<SddExpiryDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        var rows = await mandates.ListAsync(m => m.Status == SddMandateStatuses.Active || m.Status == SddMandateStatuses.Suspended, cancellationToken).ConfigureAwait(false);
        var expired = 0;
        foreach (var mandate in rows)
        {
            if (mandate.ExpiryReason(today) is not { } reason)
            {
                continue;
            }

            mandate.Status = SddMandateStatuses.Expired;
            mandates.Update(mandate);
            await store.LogAsync(mandate, SddMandateEventTypes.Expired, new { reason }, cancellationToken).ConfigureAwait(false);
            expired++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new SddExpiryDto(expired);
    }
}
