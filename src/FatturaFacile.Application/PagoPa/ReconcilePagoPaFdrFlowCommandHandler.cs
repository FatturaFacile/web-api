// <copyright file="ReconcilePagoPaFdrFlowCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="ReconcilePagoPaFdrFlowCommand"/>.</summary>
/// <param name="flows">The flows.</param>
/// <param name="reconciler">The reconciler.</param>
/// <param name="reader">The reader of the flows.</param>
public sealed class ReconcilePagoPaFdrFlowCommandHandler(IRepository<PagoPaFdrFlow> flows, PagoPaFlowReconciler reconciler, PagoPaFlowReader reader)
    : IRequestHandler<ReconcilePagoPaFdrFlowCommand, PagoPaFdrFlowDto>
{
    /// <inheritdoc/>
    public Task<PagoPaFdrFlowDto> Handle(ReconcilePagoPaFdrFlowCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaFdrFlowDto> HandleCoreAsync(ReconcilePagoPaFdrFlowCommand request, CancellationToken cancellationToken)
    {
        var id = request.FlowId ?? throw PagoPaErrors.FdrFlowNotFound();
        if (request.NamedInBody && !await flows.AnyAsync(f => f.Id == id && !f.IsDeleted, cancellationToken).ConfigureAwait(false))
        {
            throw PagoPaErrors.InvalidFlow();
        }

        var flow = await reconciler.ReconcileAsync(id, request.BankStatementLineId, cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(flow, cancellationToken).ConfigureAwait(false);
    }
}
