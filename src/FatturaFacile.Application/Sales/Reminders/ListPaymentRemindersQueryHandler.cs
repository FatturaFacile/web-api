// <copyright file="ListPaymentRemindersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Reminders;

/// <summary>
/// Handles <see cref="ListPaymentRemindersQuery"/>.
/// </summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="reminders">The reminders.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPaymentRemindersQueryHandler(IRepository<Invoice> invoices, IRepository<PaymentReminder> reminders, IMapper mapper)
    : IRequestHandler<ListPaymentRemindersQuery, IReadOnlyList<PaymentReminderDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<PaymentReminderDto>> Handle(ListPaymentRemindersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.InvoiceId, cancellationToken);
    }

    private async Task<IReadOnlyList<PaymentReminderDto>> HandleCoreAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        if (!await invoices.AnyAsync(i => i.Id == invoiceId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(Invoice), invoiceId);
        }

        var rows = await reminders.ListAsync(r => r.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(r => r.Level).ThenBy(r => r.CreatedAt).ThenBy(r => r.Id).Select(mapper.Map<PaymentReminderDto>)];
    }
}
