// <copyright file="GetPagoPaNoticeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Handles <see cref="GetPagoPaNoticeQuery"/>.
/// </summary>
/// <param name="notices">The notices.</param>
public sealed class GetPagoPaNoticeQueryHandler(IRepository<PagoPaPaymentNotice> notices) : IRequestHandler<GetPagoPaNoticeQuery, PagoPaNoticeDto>
{
    /// <inheritdoc/>
    public Task<PagoPaNoticeDto> Handle(GetPagoPaNoticeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaNoticeDto> HandleCoreAsync(GetPagoPaNoticeQuery query, CancellationToken cancellationToken)
    {
        var notice = await notices.GetByIdAsync(query.NoticeId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PagoPaNoticeNotFound();
        return PagoPaNoticePresenter.Present(notice);
    }
}
