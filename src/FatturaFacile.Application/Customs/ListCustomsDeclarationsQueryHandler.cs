// <copyright file="ListCustomsDeclarationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.TradeCompliance;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Handles <see cref="ListCustomsDeclarationsQuery"/>.</summary>
/// <param name="declarations">The declarations.</param>
/// <param name="store">The presentation of a declaration.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="assessments">The assessment decisions.</param>
public sealed class ListCustomsDeclarationsQueryHandler(IRepository<CustomsDeclaration> declarations, CustomsDeclarationStore store, IGridQuery gridQuery, ICustomsAssessmentReader assessments)
    : IRequestHandler<ListCustomsDeclarationsQuery, GridResult<CustomsDeclarationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CustomsDeclarationDto>> Handle(ListCustomsDeclarationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CustomsDeclarationDto>> HandleCoreAsync(ListCustomsDeclarationsQuery request, CancellationToken cancellationToken)
    {
        var (type, status, mrn, regime) = (request.DeclarationType, request.Status, request.Mrn, request.CustomsRegime);
        var query = declarations.Query();
        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(d => d.DeclarationType == type);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(d => d.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(mrn))
        {
            query = query.Where(d => d.Mrn == mrn);
        }

        if (!string.IsNullOrWhiteSpace(regime))
        {
            query = query.Where(d => d.CustomsRegime == regime);
        }

        var ordered = query.OrderByDescending(d => d.CreatedAt).ThenByDescending(d => d.Id);
        var page = await gridQuery.ExecuteAsync(ordered, CustomsListings.Declarations, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var decided = (await assessments.ListAsync(cancellationToken).ConfigureAwait(false)).Select(d => d.DeclarationId).ToHashSet();
        return page.Map(d =>
        {
            var dto = store.Present(d, lines: null);
            return decided.Contains(d.Id) ? dto with { WorkflowStage = CustomsWorkflowStages.Resolve(d.Status, hasAssessmentDecision: true) } : dto;
        });
    }
}
