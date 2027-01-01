// <copyright file="RecalculateCrmLeadScoresCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Handles <see cref="RecalculateCrmLeadScoresCommand"/>.</summary>
/// <param name="leads">The leads.</param>
/// <param name="scorer">The scorer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecalculateCrmLeadScoresCommandHandler(IRepository<CrmLead> leads, CrmLeadScorer scorer, IUnitOfWork unitOfWork)
    : IRequestHandler<RecalculateCrmLeadScoresCommand, CrmRecalculatedDto>
{
    /// <inheritdoc/>
    public Task<CrmRecalculatedDto> Handle(RecalculateCrmLeadScoresCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmRecalculatedDto> HandleCoreAsync(RecalculateCrmLeadScoresCommand request, CancellationToken cancellationToken)
    {
        var id = request.LeadId;
        var open = id is { } only
            ? await leads.ListAsync(l => l.Id == only, cancellationToken).ConfigureAwait(false)
            : await leads.ListAsync(l => l.Status != CrmLeadStatuses.Converted && l.Status != CrmLeadStatuses.Archived, cancellationToken).ConfigureAwait(false);
        if (id is { } key && open.Count == 0)
        {
            throw EntityNotFoundException.For(nameof(CrmLead), key);
        }

        foreach (var lead in open)
        {
            _ = await scorer.ApplyAsync(lead, cancellationToken).ConfigureAwait(false);
            leads.Update(lead);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CrmRecalculatedDto(open.Count);
    }
}
