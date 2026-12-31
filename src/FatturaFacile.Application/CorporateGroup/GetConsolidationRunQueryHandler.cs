// <copyright file="GetConsolidationRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="GetConsolidationRunQuery"/>: the user needs the permission on every company of the run.</summary>
/// <param name="access">The access rules.</param>
/// <param name="runs">The runs.</param>
/// <param name="lines">The accounts of the runs.</param>
/// <param name="eliminations">The eliminations of the runs.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetConsolidationRunQueryHandler(
    CorporateAccess access,
    IRepository<CorporateConsolidationRun> runs,
    IRepository<CorporateConsolidationLine> lines,
    IRepository<CorporateConsolidationElimination> eliminations,
    IMapper mapper)
    : IRequestHandler<GetConsolidationRunQuery, ConsolidationReportDto>
{
    /// <inheritdoc/>
    public Task<ConsolidationReportDto> Handle(GetConsolidationRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsolidationReportDto> HandleCoreAsync(GetConsolidationRunQuery request, CancellationToken cancellationToken)
    {
        var actor = await access.ResolveAsync(cancellationToken).ConfigureAwait(false);
        actor.Require(CompanyPermissions.ConsolidationView, companyId: null);
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CorporateGroupErrors.RunNotFound();
        foreach (var companyId in run.CompanyIds)
        {
            actor.Require(CompanyPermissions.ConsolidationView, companyId);
        }

        var accounts = await lines.ListAsync(l => l.RunId == run.Id, cancellationToken).ConfigureAwait(false);
        var removed = await eliminations.ListAsync(e => e.RunId == run.Id, cancellationToken).ConfigureAwait(false);
        return ConsolidationReportBuilder.Build(mapper, run, accounts, removed);
    }
}
