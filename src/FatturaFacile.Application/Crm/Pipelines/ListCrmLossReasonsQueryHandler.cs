// <copyright file="ListCrmLossReasonsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Handles <see cref="ListCrmLossReasonsQuery"/>.</summary>
/// <param name="reasons">The reasons.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCrmLossReasonsQueryHandler(
    IRepository<CrmLossReason> reasons,
    IMapper mapper)
    : IRequestHandler<ListCrmLossReasonsQuery, IReadOnlyList<CrmLossReasonDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CrmLossReasonDto>> Handle(ListCrmLossReasonsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<CrmLossReasonDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var all = await reasons.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. all.OrderBy(r => r.Sequence).ThenBy(r => r.Code, StringComparer.Ordinal).Select(r => CrmPipelinePresenter.LossReason(mapper, r))];
    }
}
