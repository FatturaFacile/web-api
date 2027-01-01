// <copyright file="GetCrmOpportunityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Handles <see cref="GetCrmOpportunityQuery"/>.</summary>
public sealed class GetCrmOpportunityQueryHandler(
    IRepository<CrmOpportunity> opportunities,
    IRepository<CrmOpportunityLineItem> lines,
    CrmOpportunityPresenter presenter,
    IMapper mapper)
    : IRequestHandler<GetCrmOpportunityQuery, CrmOpportunityDto>
{
    /// <inheritdoc/>
    public Task<CrmOpportunityDto> Handle(GetCrmOpportunityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmOpportunityDto> HandleCoreAsync(GetCrmOpportunityQuery request, CancellationToken cancellationToken)
    {
        var deal = await opportunities.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmOpportunity), request.Id);
        var dto = await presenter.PresentAsync(deal, cancellationToken).ConfigureAwait(false);
        var own = await lines.ListAsync(l => l.OpportunityId == deal.Id, cancellationToken).ConfigureAwait(false);
        dto.LineItems = [.. own.OrderBy(l => l.SortOrder).Select(mapper.Map<CrmOpportunityLineDto>)];
        return dto;
    }
}
