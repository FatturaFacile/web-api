// <copyright file="AttachTaxSwissQrBillCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="AttachTaxSwissQrBillCommand"/>.</summary>
/// <param name="store">The plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AttachTaxSwissQrBillCommandHandler(TaxSwissSchedules store, IUnitOfWork unitOfWork)
    : IRequestHandler<AttachTaxSwissQrBillCommand, TaxSwissScheduleDto>
{
    /// <inheritdoc/>
    public Task<TaxSwissScheduleDto> Handle(AttachTaxSwissQrBillCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxSwissScheduleDto> HandleCoreAsync(AttachTaxSwissQrBillCommand request, CancellationToken cancellationToken)
    {
        var schedule = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await store.InstallmentsAsync(schedule.Id, cancellationToken).ConfigureAwait(false);
        var installment = rows.FirstOrDefault(i => i.Id == request.InstallmentId) ?? throw TaxPaymentErrors.InstallmentNotFound();
        TaxSwissQrBills.Attach(installment, request.QrPayload!);
        await store.RecomputeTodayAsync(schedule, rows, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(schedule, rows);
    }
}
