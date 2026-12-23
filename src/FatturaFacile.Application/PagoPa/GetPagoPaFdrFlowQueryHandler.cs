// <copyright file="GetPagoPaFdrFlowQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="GetPagoPaFdrFlowQuery"/>.</summary>
/// <param name="flows">The flows.</param>
/// <param name="reader">The reader of the flows.</param>
public sealed class GetPagoPaFdrFlowQueryHandler(IRepository<PagoPaFdrFlow> flows, PagoPaFlowReader reader)
    : IRequestHandler<GetPagoPaFdrFlowQuery, PagoPaFdrFlowDto>
{
    /// <inheritdoc/>
    public Task<PagoPaFdrFlowDto> Handle(GetPagoPaFdrFlowQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaFdrFlowDto> HandleCoreAsync(GetPagoPaFdrFlowQuery request, CancellationToken cancellationToken)
    {
        var flow = await flows.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return flow is { IsDeleted: false }
            ? await reader.PresentAsync(flow, cancellationToken).ConfigureAwait(false)
            : throw PagoPaErrors.FdrFlowNotFound();
    }
}
