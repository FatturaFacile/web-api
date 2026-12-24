// <copyright file="PayTaxSwissInstallmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="PayTaxSwissInstallmentCommand"/>.</summary>
/// <param name="store">The plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PayTaxSwissInstallmentCommandHandler(TaxSwissSchedules store, IUnitOfWork unitOfWork)
    : IRequestHandler<PayTaxSwissInstallmentCommand, TaxSwissScheduleDto>
{
    /// <inheritdoc/>
    public Task<TaxSwissScheduleDto> Handle(PayTaxSwissInstallmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxSwissScheduleDto> HandleCoreAsync(PayTaxSwissInstallmentCommand request, CancellationToken cancellationToken)
    {
        var schedule = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await store.InstallmentsAsync(schedule.Id, cancellationToken).ConfigureAwait(false);
        var installment = rows.FirstOrDefault(i => i.Id == request.InstallmentId) ?? throw TaxPaymentErrors.InstallmentNotFound();
        if (!string.IsNullOrEmpty(request.QrPayload))
        {
            TaxSwissQrBills.Attach(installment, request.QrPayload);
        }

        installment.PaidAmount += Math.Round(request.PaidAmount!.Value, 2, MidpointRounding.AwayFromZero);
        installment.PaymentDate = request.PaymentDate;
        installment.Status = installment.PaidAmount >= installment.BilledAmount && installment.BilledAmount > 0m
            ? TaxInstallmentStatuses.Paid
            : TaxInstallmentStatuses.PartiallyPaid;
        await store.RecomputeTodayAsync(schedule, rows, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(schedule, rows);
    }
}
