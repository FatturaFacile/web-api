// <copyright file="RescoreCrmLeadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Handles <see cref="RescoreCrmLeadCommand"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="scorer">The scorer.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RescoreCrmLeadCommandHandler(IRepository<CrmLead> leads, CrmLeadScorer scorer, CrmLeadPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<RescoreCrmLeadCommand, CrmLeadDto>
{
    /// <inheritdoc/>
    public Task<CrmLeadDto> Handle(RescoreCrmLeadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmLeadDto> HandleCoreAsync(RescoreCrmLeadCommand request, CancellationToken cancellationToken)
    {
        var lead = await leads.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLead), request.Id);
        _ = await scorer.ApplyAsync(lead, cancellationToken).ConfigureAwait(false);
        leads.Update(lead);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([lead], cancellationToken).ConfigureAwait(false))[0];
    }
}
