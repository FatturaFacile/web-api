// <copyright file="GetVlmRequestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Vlm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Handles <see cref="GetVlmRequestQuery"/>.
/// </summary>
/// <param name="requests">The requests.</param>
/// <param name="reader">The presenter.</param>
public sealed class GetVlmRequestQueryHandler(IRepository<VlmRequest> requests, VlmRequestReader reader) : IRequestHandler<GetVlmRequestQuery, VlmRequestDto>
{
    /// <inheritdoc />
    public Task<VlmRequestDto> Handle(GetVlmRequestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VlmRequestDto> HandleCoreAsync(GetVlmRequestQuery request, CancellationToken cancellationToken)
    {
        var record = await requests.GetByIdAsync(request.RequestId, cancellationToken).ConfigureAwait(false) ?? throw WmsVlmErrors.RequestNotFound();
        return (await reader.PresentAsync([record], cancellationToken).ConfigureAwait(false))[0];
    }
}
