// <copyright file="IngestPagoPaRtReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="IngestPagoPaRtReceiptCommand"/>.</summary>
/// <param name="configs">The configurations.</param>
/// <param name="ingestor">The ingestor of the receipts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class IngestPagoPaRtReceiptCommandHandler(PagoPaConfigStore configs, PagoPaReceiptIngestor ingestor, IMapper mapper)
    : IRequestHandler<IngestPagoPaRtReceiptCommand, PagoPaRtReceiptDto>
{
    /// <inheritdoc/>
    public Task<PagoPaRtReceiptDto> Handle(IngestPagoPaRtReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaRtReceiptDto> HandleCoreAsync(IngestPagoPaRtReceiptCommand request, CancellationToken cancellationToken)
    {
        var config = await configs.FindAsync(request.ConfigId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false) ?? throw PagoPaErrors.InvalidConfig();
        var taken = await ingestor.IngestAsync(config, request.Payload!, request.Format, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PagoPaRtReceiptDto>(taken.Receipt);
    }
}
