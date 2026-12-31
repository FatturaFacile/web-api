// <copyright file="ListChildcareMonthlyBillsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareMonthlyBillsQuery"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="bills">The bills.</param>
/// <param name="children">The children.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="protector">The field protection.</param>
/// <param name="grid">The grid query.</param>
public sealed class ListChildcareMonthlyBillsQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareMonthlyBill> bills,
    IRepository<ChildcareChild> children,
    IRepository<Contact> contacts,
    IRepository<Invoice> invoices,
    ISecretProtector protector,
    IGridQuery grid)
    : IRequestHandler<ListChildcareMonthlyBillsQuery, GridResult<ChildcareMonthlyBillDto>>
{
    private static readonly GridColumnMap<ChildcareMonthlyBill> Columns = new GridColumnMap<ChildcareMonthlyBill>()
        .Add("child_id", x => x.ChildId)
        .Add("attended_days", x => x.AttendedDays)
        .Add("meals", x => x.Meals)
        .Add("gross_amount", x => x.GrossAmount)
        .Add("subsidy_amount", x => x.SubsidyAmount)
        .Add("net_amount", x => x.NetAmount)
        .Add("created_at", x => x.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<ChildcareMonthlyBillDto>> Handle(ListChildcareMonthlyBillsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ChildcareMonthlyBillDto>> HandleCoreAsync(ListChildcareMonthlyBillsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireBillingAsync(cancellationToken).ConfigureAwait(false);
        var period = request.Period;
        var source = bills.Query().Where(b => b.Period == period).OrderBy(b => b.CreatedAt).ThenBy(b => b.Id);
        var result = await grid.ExecuteAsync(source, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var records = await PresentAsync([.. result.Page?.Items ?? []], cancellationToken).ConfigureAwait(false);
        return result.Map(b => records[b.Id]);
    }

    private async Task<Dictionary<Guid, ChildcareMonthlyBillDto>> PresentAsync(List<ChildcareMonthlyBill> page, CancellationToken cancellationToken)
    {
        var childIds = page.Select(b => b.ChildId).Distinct().ToList();
        var found = (await children.ListAsync(c => childIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var contactIds = found.Values.Select(c => c.BillingContactId).Distinct().ToList();
        var contactNames = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => c.DisplayName);
        var invoiceIds = page.Where(b => b.InvoiceId is not null).Select(b => b.InvoiceId!.Value).ToList();
        var invoiced = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);

        return page.ToDictionary(b => b.Id, b =>
        {
            var child = found.GetValueOrDefault(b.ChildId);
            var invoice = b.InvoiceId is { } id ? invoiced.GetValueOrDefault(id) : null;
            var status = "draft";
            if (b.InvoiceId is not null)
            {
                status = string.Equals(invoice?.PaymentStatus, InvoiceStatuses.Paid, StringComparison.Ordinal) ? "paid" : "issued";
            }

            return new ChildcareMonthlyBillDto(
                b.Id,
                b.ChildId,
                b.Period,
                b.AttendedDays,
                b.Meals,
                b.GrossAmount,
                b.SubsidyAmount,
                b.NetAmount,
                b.SubsidyRuleId,
                b.InvoiceId,
                child is null ? null : $"{protector.Unprotect(child.FirstNameProtected)} {protector.Unprotect(child.LastNameProtected)}",
                child?.BillingContactId,
                child is null ? null : contactNames.GetValueOrDefault(child.BillingContactId),
                status,
                invoice?.Currency ?? "EUR",
                b.CreatedAt,
                b.UpdatedAt);
        });
    }
}
