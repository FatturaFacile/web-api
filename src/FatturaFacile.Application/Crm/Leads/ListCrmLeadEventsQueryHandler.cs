// <copyright file="ListCrmLeadEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="ListCrmLeadEventsQuery"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="events">The behaviour.</param>
public sealed class ListCrmLeadEventsQueryHandler(IRepository<CrmLead> leads, IRepository<CrmLeadActivityEvent> events)
    : IRequestHandler<ListCrmLeadEventsQuery, IReadOnlyList<CrmLeadEventDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmLeadEventDto>> Handle(ListCrmLeadEventsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmLeadEventDto>> HandleCoreAsync(ListCrmLeadEventsQuery request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        if (!await leads.AnyAsync(l => l.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(CrmLead), id);
        }

        var entries = await events.ListAsync(e => e.LeadId == id, cancellationToken).ConfigureAwait(false);
        return [.. entries.OrderByDescending(e => e.OccurredAt).Take(200).Select(CrmLeadEventDto.From)];
    }
}
