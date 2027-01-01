// <copyright file="DetectCrmLeadDuplicatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="DetectCrmLeadDuplicatesQuery"/>.</summary>
/// <param name="deduplicator">The deduplicator.</param>
/// <param name="leads">The leads.</param>
/// <param name="presenter">The presenter.</param>
public sealed class DetectCrmLeadDuplicatesQueryHandler(CrmLeadDeduplicator deduplicator, IRepository<CrmLead> leads, CrmLeadPresenter presenter)
    : IRequestHandler<DetectCrmLeadDuplicatesQuery, IReadOnlyList<CrmLeadDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmLeadDto>> Handle(DetectCrmLeadDuplicatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CrmLeadDto>> HandleCoreAsync(DetectCrmLeadDuplicatesQuery request, CancellationToken cancellationToken)
    {
        var probe = new CrmLead { Email = request.Email, Phone = request.Phone, CompanyName = request.CompanyName, VatNumber = request.VatNumber };
        var matches = await deduplicator.FindAsync(probe, cancellationToken).ConfigureAwait(false);
        var ids = matches.Where(m => string.Equals(m.RecordType, "lead", StringComparison.Ordinal)).Select(m => m.RecordId).ToList();
        var found = await leads.ListAsync(l => ids.Contains(l.Id), cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(found, cancellationToken).ConfigureAwait(false);
    }
}
