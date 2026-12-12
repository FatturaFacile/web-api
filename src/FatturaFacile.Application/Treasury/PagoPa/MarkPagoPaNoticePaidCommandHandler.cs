// <copyright file="MarkPagoPaNoticePaidCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Handles <see cref="MarkPagoPaNoticePaidCommand"/>.
/// </summary>
/// <param name="notices">The notices.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MarkPagoPaNoticePaidCommandHandler(IRepository<PagoPaPaymentNotice> notices, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<MarkPagoPaNoticePaidCommand, PagoPaNoticeDto>
{
    /// <inheritdoc/>
    public Task<PagoPaNoticeDto> Handle(MarkPagoPaNoticePaidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaNoticeDto> HandleCoreAsync(MarkPagoPaNoticePaidCommand command, CancellationToken cancellationToken)
    {
        var notice = await notices.GetByIdAsync(command.NoticeId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PagoPaNoticeNotFound();
        if (!notice.IsPending)
        {
            throw TreasuryErrors.PagoPaNoticeNotPayable();
        }

        notice.MarkPaid(clock.UtcNow);
        notices.Update(notice);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PagoPaNoticePresenter.Present(notice);
    }
}
