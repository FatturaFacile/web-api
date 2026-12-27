// <copyright file="RefreshOaiReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="RefreshOaiReceiptCommand"/>.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RefreshOaiReceiptCommandHandler(OaiReceipts receipts, IMapper mapper) : IRequestHandler<RefreshOaiReceiptCommand, OaiReceiptDto>
{
    /// <inheritdoc/>
    public Task<OaiReceiptDto> Handle(RefreshOaiReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiReceiptDto> HandleCoreAsync(RefreshOaiReceiptCommand request, CancellationToken cancellationToken)
    {
        var row = await receipts.RequireAsync(request.Segment, request.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<OaiReceiptDto>(await receipts.RefreshAsync(row, cancellationToken).ConfigureAwait(false));
    }
}
