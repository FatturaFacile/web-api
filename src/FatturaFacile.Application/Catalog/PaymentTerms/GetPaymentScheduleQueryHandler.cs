// <copyright file="GetPaymentScheduleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Handles <see cref="GetPaymentScheduleQuery"/>.
/// </summary>
/// <param name="terms">The payment term repository.</param>
/// <param name="installments">The installment repository.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPaymentScheduleQueryHandler(IRepository<PaymentTerm> terms, IRepository<PaymentTermInstallment> installments, IDateTimeProvider clock)
    : IRequestHandler<GetPaymentScheduleQuery, PaymentScheduleDto>
{
    /// <inheritdoc/>
    public Task<PaymentScheduleDto> Handle(GetPaymentScheduleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentScheduleDto> HandleCoreAsync(GetPaymentScheduleQuery query, CancellationToken cancellationToken)
    {
        var term = await terms.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PaymentTerm), query.Id);
        var children = await installments.ListAsync(i => i.PaymentTermId == query.Id, cancellationToken).ConfigureAwait(false);
        var baseDate = DateOnly.FromDateTime(query.Date.Value ?? clock.UtcNow);
        var schedule = PaymentScheduleCalculator.Compute(term, children, query.Amount.Value!.Value, baseDate);
        return new PaymentScheduleDto(term.Id, term.Code, baseDate, schedule.Total, schedule.Installments, schedule.Discount);
    }
}
