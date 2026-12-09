// <copyright file="SendPaymentReminderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.QrBills;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Reminders;

/// <summary>
/// Handles <see cref="SendPaymentReminderCommand"/> (Laravel "SendPaymentReminder" with "force"). The reminder is stored
/// as queued: no mail transport delivers it yet.
/// </summary>
/// <param name="stores">The records of a reminder.</param>
/// <param name="qrBills">Builds the QR-bill that goes with a Swiss reminder.</param>
/// <param name="events">The document events.</param>
/// <param name="calendar">The day of the tenant.</param>
/// <param name="unitOfWork">The unit of work: the reminder, its event and the QR reference are saved together.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SendPaymentReminderCommandHandler(
    PaymentReminderStores stores,
    InvoiceQrBillFactory qrBills,
    IDocumentEventRecorder events,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SendPaymentReminderCommand, PaymentReminderDto>
{
    private const string InvoiceField = "invoice";
    private const string Switzerland = "CH";

    /// <inheritdoc />
    public Task<PaymentReminderDto> Handle(SendPaymentReminderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.InvoiceId, cancellationToken);
    }

    private static bool IsSwiss(Invoice invoice, Tenant tenant, Contact contact) =>
        string.Equals(invoice.Currency, "CHF", StringComparison.Ordinal)
        || string.Equals(invoice.Jurisdiction, Switzerland, StringComparison.Ordinal)
        || string.Equals(tenant.Country, Switzerland, StringComparison.OrdinalIgnoreCase)
        || string.Equals(contact.Country, Switzerland, StringComparison.OrdinalIgnoreCase);

    private async Task<PaymentReminderDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await stores.Invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), id);
        if (invoice.IsProforma || invoice.IsCreditNote || string.Equals(invoice.PaymentStatus, InvoiceStatuses.Paid, StringComparison.Ordinal))
        {
            throw RequestValidationException.ForField(InvoiceField, "Only unpaid, payable invoices can be reminded.");
        }

        var contact = await stores.Contacts.GetByIdAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false);
        if (contact is null || string.IsNullOrWhiteSpace(contact.Email))
        {
            throw RequestValidationException.ForField(InvoiceField, "The contact has no email address.");
        }

        var tenantId = invoice.TenantId ?? Guid.Empty;
        var tenant = await stores.Tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), tenantId);
        var settings = PaymentReminderSettings.From(tenant);
        var previous = await stores.Reminders.ListAsync(r => r.InvoiceId == id, cancellationToken).ConfigureAwait(false);
        var level = Math.Min((previous.Count == 0 ? 0 : previous.Max(r => r.Level)) + 1, settings.MaxLevel);

        var outstanding = invoice.OutstandingAmount;
        var rate = settings.InterestRatePercent;
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var reminder = new PaymentReminder(id, level, contact.Email);
        reminder.AssignTenant(invoice.TenantId);
        reminder.Claim(outstanding, settings.Fee(level), rate, DefaultInterest.Compute(outstanding, rate, invoice.DueDate, today, invoice.Currency));
        if (IsSwiss(invoice, tenant, contact))
        {
            await TryAttachQrBillAsync(reminder, invoice, cancellationToken).ConfigureAwait(false);
        }

        await stores.Reminders.AddAsync(reminder, cancellationToken).ConfigureAwait(false);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["level"] = level,
            ["reminder_id"] = reminder.Id,
            ["dunning_fee"] = reminder.DunningFee,
            ["interest_amount"] = reminder.InterestAmount,
            ["total_claimed_amount"] = reminder.TotalClaimedAmount,
            ["qr_bill_attached"] = reminder.QrBillAttached,
        };
        await events.RecordAsync(DocumentTypes.Invoice, id, "reminder_queued", payload, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PaymentReminderDto>(reminder);
    }

    /// <summary>
    /// The slip is a convenience: a reminder goes without it when the data cannot produce one.
    /// </summary>
    /// <param name="reminder">The new reminder.</param>
    /// <param name="invoice">The tracked invoice.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task completing once the slip was tried.</returns>
    private async Task TryAttachQrBillAsync(PaymentReminder reminder, Invoice invoice, CancellationToken cancellationToken)
    {
        try
        {
            var bill = await qrBills.BuildAsync(invoice, cancellationToken).ConfigureAwait(false);
            reminder.AttachQrBill(bill.Request.Reference);
        }
        catch (BusinessRuleViolationException)
        {
            // Not attached.
        }
    }
}
