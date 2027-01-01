// <copyright file="RecordCrmLeadBehaviorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="RecordCrmLeadBehaviorCommand"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="scorer">The scorer.</param>
/// <param name="settings">The settings.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordCrmLeadBehaviorCommandHandler(
    IRepository<CrmLead> leads,
    CrmLeadScorer scorer,
    CrmLeadSettingsStore settings,
    CrmLeadPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordCrmLeadBehaviorCommand, CrmLeadDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadDto> Handle(RecordCrmLeadBehaviorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadDto> HandleCoreAsync(RecordCrmLeadBehaviorCommand request, CancellationToken cancellationToken)
    {
        var lead = await leads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), request.Id);
        var count = request.Count ?? 1;
        switch (request.Event)
        {
            case "email_open":
                lead.EmailOpens += count;
                break;
            case "catalog_download":
                lead.CatalogDownloads += count;
                break;
            default:
                lead.SiteVisits += count;
                break;
        }

        _ = await scorer.ApplyAsync(lead, cancellationToken).ConfigureAwait(false);
        var setting = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        if (lead.Score >= setting.AutoQualifyThreshold && string.Equals(lead.Status, CrmLeadStatuses.New, StringComparison.Ordinal))
        {
            lead.Status = CrmLeadStatuses.Qualified;
        }

        leads.Update(lead);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([lead], cancellationToken).ConfigureAwait(false))[0];
    }
}
