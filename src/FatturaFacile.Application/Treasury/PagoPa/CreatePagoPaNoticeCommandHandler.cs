// <copyright file="CreatePagoPaNoticeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Handles <see cref="CreatePagoPaNoticeCommand"/>: takes the next progressive number of the tenant, builds the IUV and the notice code
/// and stores a pending notice. Two requests that take the same number are told apart by the unique index of the IUV: the later one
/// answers 409 and can be retried.
/// </summary>
/// <param name="notices">The notices.</param>
/// <param name="counters">The IUV counters.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePagoPaNoticeCommandHandler(IRepository<PagoPaPaymentNotice> notices, IRepository<PagoPaIuvCounter> counters, IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePagoPaNoticeCommand, PagoPaNoticeDto>
{
    /// <inheritdoc/>
    public Task<PagoPaNoticeDto> Handle(CreatePagoPaNoticeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PagoPaNoticeDto> HandleCoreAsync(CreatePagoPaNoticeCommand command, CancellationToken cancellationToken)
    {
        var sequence = await NextSequenceAsync(cancellationToken).ConfigureAwait(false);
        var iuv = PagoPaCodes.BuildIuv(sequence);
        var amount = Math.Round(command.Amount.Value!.Value, 2, MidpointRounding.AwayFromZero);
        var notice = new PagoPaPaymentNotice(
            command.DebtorName.Value!,
            amount,
            command.Currency.Value ?? CreatePagoPaNoticeCommandValidator.Currency,
            command.DueDate.Value!.Value,
            command.Causale.Value!,
            iuv,
            PagoPaCodes.BuildNoticeCode(iuv),
            command.CreditorFiscalCode.Value!);
        notice.Link(command.InvoiceId.Value, command.ReferenceType.Value, command.ReferenceId.Value, command.DebtorFiscalCode.Value);
        await notices.AddAsync(notice, cancellationToken).ConfigureAwait(false);
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            // Another request took the same progressive number (or created the counter of the tenant) first.
            throw TreasuryErrors.PagoPaIuvConflict();
        }

        return PagoPaNoticePresenter.Present(notice);
    }

    private async Task<long> NextSequenceAsync(CancellationToken cancellationToken)
    {
        var counter = (await counters.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (counter is null)
        {
            counter = new PagoPaIuvCounter();
            var first = counter.TakeNext();
            await counters.AddAsync(counter, cancellationToken).ConfigureAwait(false);
            return first;
        }

        var next = counter.TakeNext();
        counters.Update(counter);
        return next;
    }
}
