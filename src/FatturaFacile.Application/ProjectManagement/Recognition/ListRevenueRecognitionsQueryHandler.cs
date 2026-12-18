// <copyright file="ListRevenueRecognitionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>Handles <see cref="ListRevenueRecognitionsQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="recognitions">The runs.</param>
/// <param name="gridQuery">The grid runner.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRevenueRecognitionsQueryHandler(ProjectBook projects, IRepository<PrjRevenueRecognition> recognitions, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListRevenueRecognitionsQuery, GridResult<RevenueRecognitionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RevenueRecognitionDto>> Handle(ListRevenueRecognitionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RevenueRecognitionDto>> HandleCoreAsync(ListRevenueRecognitionsQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var query = recognitions.Query().Where(r => r.ProjectId == project.Id).OrderByDescending(r => r.AccountingPeriodDate);
        var result = await gridQuery.ExecuteAsync(query, RecognitionListing.Recognitions, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RevenueRecognitionDto>);
    }
}
