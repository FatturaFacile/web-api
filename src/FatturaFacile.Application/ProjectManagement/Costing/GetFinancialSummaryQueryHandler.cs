// <copyright file="GetFinancialSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Handles <see cref="GetFinancialSummaryQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="summaries">The summaries.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetFinancialSummaryQueryHandler(
    ProjectBook projects,
    IRepository<PrjFinancialSummary> summaries,
    IMapper mapper) : IRequestHandler<GetFinancialSummaryQuery, FinancialSummaryDto?>
{
    /// <inheritdoc/>
    public Task<FinancialSummaryDto?> Handle(GetFinancialSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FinancialSummaryDto?> HandleCoreAsync(GetFinancialSummaryQuery request, CancellationToken cancellationToken)
    {

        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var found = await summaries.ListAsync(s => s.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? mapper.Map<FinancialSummaryDto>(found[0]) : null;
    }
}
