// <copyright file="GetOaiReceiptQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiReceiptQuery"/>.</summary>
/// <param name="rows">The receipts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOaiReceiptQueryHandler(OaiReceipts rows, IMapper mapper) : IRequestHandler<GetOaiReceiptQuery, OaiReceiptDto>
{
    /// <inheritdoc/>
    public Task<OaiReceiptDto> Handle(GetOaiReceiptQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiReceiptDto> HandleCoreAsync(GetOaiReceiptQuery request, CancellationToken cancellationToken)
        => mapper.Map<OaiReceiptDto>(await rows.RequireAsync(request.Segment, request.Id, cancellationToken).ConfigureAwait(false));
}
