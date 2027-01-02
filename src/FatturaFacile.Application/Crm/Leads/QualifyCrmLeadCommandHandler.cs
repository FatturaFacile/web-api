// <copyright file="QualifyCrmLeadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Automation;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="QualifyCrmLeadCommand"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="automation">The automation triggers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class QualifyCrmLeadCommandHandler(
    IRepository<CrmLead> leads,
    CrmLeadPresenter presenter,
    CrmAutomationEnroller automation,
    IUnitOfWork unitOfWork)
    : IRequestHandler<QualifyCrmLeadCommand, CrmLeadDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadDto> Handle(QualifyCrmLeadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadDto> HandleCoreAsync(QualifyCrmLeadCommand request, CancellationToken cancellationToken)
    {
        var lead = await leads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), request.Id);
        if (lead.Status is not (CrmLeadStatuses.Qualified or CrmLeadStatuses.Converted))
        {
            lead.Status = CrmLeadStatuses.Qualified;
            leads.Update(lead);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            _ = await automation.EnrollFromTriggerAsync(CrmAutomationTriggers.LeadQualified, contactId: null, lead.Id, cancellationToken).ConfigureAwait(false);
        }

        return (await presenter.PresentAsync([lead], cancellationToken).ConfigureAwait(false))[0];
    }
}
