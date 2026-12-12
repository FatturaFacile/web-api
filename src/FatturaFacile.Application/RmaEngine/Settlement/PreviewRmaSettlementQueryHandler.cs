// <copyright file="PreviewRmaSettlementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RmaEngine.Authorizations;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// Previews the settlement of an inspected return.
/// </summary>
/// <param name="reader">The reader of the returns.</param>
/// <param name="rmaLines">The lines of the returns.</param>
/// <param name="planner">The planner.</param>
public sealed class PreviewRmaSettlementQueryHandler(
    RmaAuthorizationReader reader,
    IRepository<RmaAuthorizationLine> rmaLines,
    RmaSettlementPlanner planner) : IRequestHandler<PreviewRmaSettlementQuery, RmaSettlementPlanDto>
{
    /// <inheritdoc/>
    public Task<RmaSettlementPlanDto> Handle(PreviewRmaSettlementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaSettlementPlanDto> HandleCoreAsync(PreviewRmaSettlementQuery request, CancellationToken cancellationToken)
    {
        var rma = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await rmaLines.ListAsync(l => l.RmaId == rma.Id, cancellationToken).ConfigureAwait(false);
        return await planner.PlanAsync(rma, lines, request.Resolutions.Value ?? [], cancellationToken).ConfigureAwait(false);
    }
}
