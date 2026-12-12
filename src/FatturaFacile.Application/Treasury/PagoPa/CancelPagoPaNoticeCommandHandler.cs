// <copyright file="CancelPagoPaNoticeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Handles <see cref="CancelPagoPaNoticeCommand"/>.
/// </summary>
/// <param name="notices">The notices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelPagoPaNoticeCommandHandler(IRepository<PagoPaPaymentNotice> notices, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelPagoPaNoticeCommand, PagoPaNoticeDto>
{
    /// <inheritdoc/>
    public Task<PagoPaNoticeDto> Handle(CancelPagoPaNoticeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaNoticeDto> HandleCoreAsync(CancelPagoPaNoticeCommand command, CancellationToken cancellationToken)
    {
        var notice = await notices.GetByIdAsync(command.NoticeId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PagoPaNoticeNotFound();
        if (!notice.IsPending)
        {
            throw TreasuryErrors.PagoPaNoticeNotCancellable();
        }

        notice.Cancel();
        notices.Update(notice);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PagoPaNoticePresenter.Present(notice);
    }
}
