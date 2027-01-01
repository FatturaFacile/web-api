// <copyright file="DisqualifyCrmLeadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="DisqualifyCrmLeadCommand"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DisqualifyCrmLeadCommandHandler(
    IRepository<CrmLead> leads,
    CrmLeadPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DisqualifyCrmLeadCommand, CrmLeadDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadDto> Handle(DisqualifyCrmLeadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadDto> HandleCoreAsync(DisqualifyCrmLeadCommand request, CancellationToken cancellationToken)
    {
        var lead = await leads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), request.Id);
        if (string.Equals(lead.Status, CrmLeadStatuses.Converted, StringComparison.Ordinal))
        {
            throw new ConflictException("crm_lead_converted", "The lead has already been converted.");
        }

        lead.Status = CrmLeadStatuses.Disqualified;
        lead.DisqualificationReason = request.Reason;
        leads.Update(lead);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([lead], cancellationToken).ConfigureAwait(false))[0];
    }
}
