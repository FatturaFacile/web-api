// <copyright file="GetValuationScurveQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Handles <see cref="GetValuationScurveQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="valuations">The valuations.</param>
public sealed class GetValuationScurveQueryHandler(ProjectBook projects, IRepository<PrjWipValuation> valuations)
    : IRequestHandler<GetValuationScurveQuery, IReadOnlyList<ValuationPointDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ValuationPointDto>> Handle(GetValuationScurveQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ValuationPointDto>> HandleCoreAsync(GetValuationScurveQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var found = await valuations.ListAsync(v => v.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        return
        [
            .. found.OrderBy(v => v.AsOfDate).Select(v => new ValuationPointDto
            {
                AsOfDate = v.AsOfDate,
                PvBcws = v.PvBcws,
                EvBcwp = v.EvBcwp,
                AcAcwp = v.AcAcwp,
                Eac = v.Eac,
                Cpi = v.Cpi,
                Spi = v.Spi,
                PocPct = v.PocPct,
            }),
        ];
    }
}
