// <copyright file="InvoiceScheduleReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// Presents the billed periods of a subscription, with the number and the status of their invoices when asked.
/// </summary>
/// <param name="invoices">The invoices.</param>
public sealed class InvoiceScheduleReader(IRepository<Invoice> invoices)
{
    /// <summary>Presents billed periods.</summary>
    /// <param name="periods">The periods.</param>
    /// <param name="withInvoices">Whether to load the number, status and payment status of the invoices.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The periods as the API shows them, in the same order.</returns>
    public Task<IReadOnlyList<InvoiceScheduleDto>> PresentAsync(IReadOnlyList<InvoiceSchedule> periods, bool withInvoices, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(periods);
        return RunAsync();

        async Task<IReadOnlyList<InvoiceScheduleDto>> RunAsync()
        {
            var ids = periods.Where(p => p.InvoiceId is not null).Select(p => p.InvoiceId!.Value).Distinct().ToArray();
            var found = withInvoices && ids.Length > 0
                ? (await invoices.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id)
                : [];
            return
            [
                .. periods.Select(p =>
                {
                    var invoice = p.InvoiceId is { } id ? found.GetValueOrDefault(id) : null;
                    return new InvoiceScheduleDto(
                        p.Id,
                        p.SubscriptionId,
                        p.BillingKind,
                        p.Status,
                        p.ServicePeriodStart,
                        p.ServicePeriodEnd,
                        p.ScheduledBillingDate,
                        p.NetAmount,
                        p.EstimatedAmount,
                        p.InvoiceId,
                        invoice?.InvoiceNumber,
                        invoice?.Status,
                        invoice?.PaymentStatus,
                        p.CreditNoteId,
                        p.BillingRunId,
                        p.Error,
                        p.CreatedAt);
                }),
            ];
        }
    }
}
