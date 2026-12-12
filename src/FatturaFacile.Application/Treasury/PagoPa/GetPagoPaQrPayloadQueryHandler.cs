// <copyright file="GetPagoPaQrPayloadQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Handles <see cref="GetPagoPaQrPayloadQuery"/>.
/// </summary>
/// <param name="notices">The notices.</param>
public sealed class GetPagoPaQrPayloadQueryHandler(IRepository<PagoPaPaymentNotice> notices) : IRequestHandler<GetPagoPaQrPayloadQuery, PagoPaQrPayloadDto>
{
    /// <inheritdoc/>
    public Task<PagoPaQrPayloadDto> Handle(GetPagoPaQrPayloadQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaQrPayloadDto> HandleCoreAsync(GetPagoPaQrPayloadQuery query, CancellationToken cancellationToken)
    {
        var notice = await notices.GetByIdAsync(query.NoticeId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PagoPaNoticeNotFound();
        return new PagoPaQrPayloadDto(PagoPaCodes.QrPayload(notice));
    }
}
