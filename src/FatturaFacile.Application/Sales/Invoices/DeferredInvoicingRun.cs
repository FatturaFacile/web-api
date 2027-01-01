// <copyright file="DeferredInvoicingRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The deferred billing run (Laravel "OrderBillingService::runDeferredInvoicing"): one deferred invoice per customer and
/// currency for every delivery note dispatched on or before a date and not billed yet. Each group is invoiced in a transaction
/// of its own, so a group refused by a business rule (a missing exchange rate, a note billed meanwhile) leaves nothing behind
/// and does not stop the others: its error is returned with its notes.
/// </summary>
/// <param name="notes">The delivery note repository.</param>
/// <param name="noteItems">The delivery note line repository.</param>
/// <param name="orders">The order repository.</param>
/// <param name="billing">The billing lines.</param>
/// <param name="invoicer">The deferred invoicer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeferredInvoicingRun(
    IRepository<DeliveryNote> notes,
    IRepository<DeliveryNoteItem> noteItems,
    IRepository<SalesOrder> orders,
    InvoiceBilling billing,
    DeferredInvoicer invoicer,
    IUnitOfWork unitOfWork)
{
    private const string NoCurrency = "";

    /// <summary>
    /// Runs the deferred billing.
    /// </summary>
    /// <param name="upToDate">The last dispatch date to bill.</param>
    /// <param name="contactId">Restricts the run to one customer, or <see langword="null"/> for all.</param>
    /// <param name="overrides">The date and due date the invoices carry (what else the caller states is ignored).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoices and the refused groups.</returns>
    public Task<DeferredRunResultDto> RunAsync(DateOnly upToDate, Guid? contactId, BillingOverrides overrides, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(overrides);
        return RunCoreAsync(upToDate, contactId, overrides, cancellationToken);
    }

    private static string MessageOf(Exception exception) =>
        exception is RequestValidationException refused
            ? refused.Errors.Values.SelectMany(messages => messages).FirstOrDefault() ?? refused.Message
            : exception.Message;

    private async Task<DeferredRunResultDto> RunCoreAsync(DateOnly upToDate, Guid? contactId, BillingOverrides overrides, CancellationToken cancellationToken)
    {
        var candidates = (await notes.ListAsync(
                n => n.Status == DeliveryNoteStatus.Issued && n.Date <= upToDate && (contactId == null || n.ContactId == contactId),
                cancellationToken).ConfigureAwait(false))
            .Where(n => !string.Equals(n.Type, DeliveryNote.Consignment, StringComparison.Ordinal))
            .OrderBy(n => n.Date).ThenBy(n => n.DdtNumber, StringComparer.Ordinal).ThenBy(n => n.Id)
            .ToList();
        var unbilled = new List<DeliveryNote>();
        foreach (var note in candidates)
        {
            var lines = await noteItems.ListAsync(i => i.DeliveryNoteId == note.Id, cancellationToken).ConfigureAwait(false);
            if (!await billing.DeliveryNoteBilledAsync(note, lines, cancellationToken).ConfigureAwait(false))
            {
                unbilled.Add(note);
            }
        }

        var orderIds = unbilled.Where(n => n.SalesOrderId is not null).Select(n => n.SalesOrderId!.Value).Distinct().ToList();
        var currencies = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id, o => o.Currency);
        var groups = unbilled
            .GroupBy(n => (n.ContactId, Currency: n.SalesOrderId is { } id ? currencies.GetValueOrDefault(id, NoCurrency) : NoCurrency))
            .ToList();
        var invoices = new List<InvoiceDto>();
        var errors = new List<DeferredRunErrorDto>();
        foreach (var group in groups)
        {
            var ids = group.Select(n => n.Id).ToList();
            var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            await using (transaction.ConfigureAwait(false))
            {
                try
                {
                    var invoice = await invoicer.IssueAsync(ids, overrides, cancellationToken).ConfigureAwait(false);
                    _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                    await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
                    invoices.Add(invoice);
                }
                catch (Exception exception) when (exception is RequestValidationException or BusinessRuleViolationException or FieldRuleViolationException)
                {
                    // The rows the group had already staged would otherwise be saved with the next one
                    await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                    unitOfWork.DiscardChanges();
                    errors.Add(new DeferredRunErrorDto(group.Key.ContactId, ids, MessageOf(exception)));
                }
            }
        }

        return new DeferredRunResultDto(invoices, errors);
    }
}
