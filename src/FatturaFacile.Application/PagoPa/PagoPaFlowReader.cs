// <copyright file="PagoPaFlowReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Builds the flows of the settlement the API returns, with their payment lines when asked.</summary>
/// <param name="items">The payment lines.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PagoPaFlowReader(IRepository<PagoPaFdrFlowItem> items, IMapper mapper)
{
    /// <summary>Presents a flow with its payment lines.</summary>
    /// <param name="flow">The flow.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What is returned.</returns>
    public Task<PagoPaFdrFlowDto> PresentAsync(PagoPaFdrFlow flow, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(flow);
        return PresentCoreAsync(flow, cancellationToken);
    }

    /// <summary>Presents a flow without its payment lines.</summary>
    /// <param name="flow">The flow.</param>
    /// <returns>What is returned.</returns>
    public PagoPaFdrFlowDto Summarize(PagoPaFdrFlow flow)
    {
        ArgumentNullException.ThrowIfNull(flow);
        return mapper.Map<PagoPaFdrFlowDto>(flow);
    }

    private async Task<PagoPaFdrFlowDto> PresentCoreAsync(PagoPaFdrFlow flow, CancellationToken cancellationToken)
    {
        var flowId = flow.Id;
        var lines = await items.ListAsync(i => i.FdrFlowId == flowId && !i.IsDeleted, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PagoPaFdrFlowDto>(flow) with
        {
            Items = [.. lines.OrderBy(i => i.Iuv, StringComparer.Ordinal).ThenBy(i => i.Id).Select(mapper.Map<PagoPaFdrItemDto>)],
        };
    }
}
