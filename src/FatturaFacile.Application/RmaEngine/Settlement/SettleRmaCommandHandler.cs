// <copyright file="SettleRmaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.Ledger;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Returns.Warranties;
using FatturaFacile.Application.RmaEngine.Authorizations;
using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Application.RmaEngine.Lifecycle;
using FatturaFacile.Application.Sales.CreditNotes;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// Settles an inspected return (Laravel "SettleRmaFinancialResolutionHandler"). The credit note lines produce one fiscal document (TD04 for
/// Italy, Gutschrift for Switzerland) and optionally the bank refund order; replacement lines produce a zero-charge sales order; store credit
/// lines are recorded on the return. Afterwards the commissions of the invoice are re-synchronised, which takes back their share.
/// </summary>
/// <param name="reader">The reader of the returns.</param>
/// <param name="rmaLines">The lines of the returns.</param>
/// <param name="planner">The planner.</param>
/// <param name="access">The approval access.</param>
/// <param name="machine">The state machine.</param>
/// <param name="issuer">The credit note issuer.</param>
/// <param name="mediator">The mediator.</param>
/// <param name="products">The products.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="documents">The linked documents.</param>
/// <param name="commissions">The commission accrual.</param>
/// <param name="tenants">The tenant of the request.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SettleRmaCommandHandler(
    RmaAuthorizationReader reader,
    IRepository<RmaAuthorizationLine> rmaLines,
    RmaSettlementPlanner planner,
    RmaEngineApprovalAccess access,
    RmaStateMachine machine,
    CorrectiveNoteIssuer issuer,
    ISender mediator,
    IRepository<CatalogProduct> products,
    IRepository<Contact> contacts,
    IRepository<RmaLinkedDocument> documents,
    CommissionAccrualService commissions,
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<SettleRmaCommand, RmaAuthorizationDto>
{
    private static readonly JsonSerializerOptions SummaryOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <inheritdoc/>
    public Task<RmaAuthorizationDto> Handle(SettleRmaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Format(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Meta(params (string Name, string? Value)[] values) =>
        JsonSerializer.Serialize(values.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal));

    private async Task<RmaAuthorizationDto> HandleCoreAsync(SettleRmaCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var rma = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var lines = await rmaLines.ListAsync(l => l.RmaId == rma.Id, cancellationToken).ConfigureAwait(false);
        var plan = await planner.PlanAsync(rma, lines, command.Resolutions.Value ?? [], cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        foreach (var row in plan.Lines)
        {
            var line = lines.First(l => l.Id == row.LineId);
            line.RecordSettlement(row.FinancialResolution, row.RestockingFeePercent, row.RestockingFeeAmount, row.NetRefundAmount, row.ReplacementProductId, now);
            rmaLines.Update(line);
        }

        var credited = await RefundAsync(rma, plan, command, cancellationToken).ConfigureAwait(false);
        await ReplaceAsync(rma, plan, cancellationToken).ConfigureAwait(false);
        await StoreCreditAsync(rma, plan, cancellationToken).ConfigureAwait(false);
        var refund = Math.Round(plan.Totals.CreditNoteGross + plan.Totals.StoreCreditGross, 2, MidpointRounding.AwayFromZero);
        var pending = credited is null && plan.Totals.CreditNoteGross > 0m;
        var summary = JsonSerializer.Serialize(new { totals = plan.Totals, fiscal = plan.Fiscal, clawbacks = plan.Clawbacks, credit_note_pending = pending }, SummaryOptions);
        rma.RecordSettlement(refund, summary);
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal) { ["total_refund_amount"] = refund };
        await machine.TransitionAsync(rma, RmaEngineStatuses.Settled, currentUser.UserId, metadata, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (credited is { } note && plan.Clawbacks.Ratio > 0m)
        {
            await commissions.SyncInvoiceAsync(note, cancellationToken).ConfigureAwait(false);
            if (plan.Clawbacks.CommissionEntries > 0)
            {
                await AddDocumentAsync(rma, RmaEngineDocumentTypes.CommissionReversal, documentId: null, rma.RmaNumber, amount: null, Meta(("ratio", Format(plan.Clawbacks.Ratio)), ("entries", plan.Clawbacks.CommissionEntries.ToString(CultureInfo.InvariantCulture))), cancellationToken).ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> RefundAsync(RmaAuthorization rma, RmaSettlementPlanDto plan, SettleRmaCommand command, CancellationToken cancellationToken)
    {
        var rows = plan.Lines.Where(l => string.Equals(l.FinancialResolution, RmaEngineResolutions.CreditNoteRefund, StringComparison.Ordinal)).ToList();
        if (rows.Count == 0 || command.IssueCreditNoteNow.Value == false)
        {
            return null;
        }

        var items = rows.ConvertAll(r => new InvoiceLineInput(
            r.ProductId,
            r.Description,
            r.Quantity,
            r.Quantity > 0m ? Math.Round(r.NetRefundAmount / r.Quantity, 4, MidpointRounding.AwayFromZero) : 0m,
            r.Natura is null ? r.TaxRate : 0m,
            DiscountPercentage: 0m));
        var note = await issuer.IssueAsync(
            new CorrectiveNoteRequest(
                rma.OriginalSalesInvoiceId!.Value,
                CorrectiveNoteKind.Credit,
                Date: null,
                DueDate: null,
                "Credit note for return " + rma.RmaNumber + " on invoice " + plan.Fiscal.OriginalDocumentNumber,
                items,
                plan.Fiscal.Natura),
            cancellationToken).ConfigureAwait(false);
        var meta = Meta(("document_type", plan.Fiscal.DocumentType), ("posted", "true"), ("original_invoice_id", rma.OriginalSalesInvoiceId.Value.ToString("D")));
        await AddDocumentAsync(rma, RmaEngineDocumentTypes.CreditNote, note.Id, note.InvoiceNumber, rows.Sum(r => r.NetRefundAmount), meta, cancellationToken).ConfigureAwait(false);
        if (string.Equals(command.RefundMethod.Value, SettleRmaCommand.RefundBankTransfer, StringComparison.Ordinal) && plan.Totals.CreditNoteGross > 0m)
        {
            await BankRefundAsync(rma, plan.Totals.CreditNoteGross, command.RefundIban.Value, cancellationToken).ConfigureAwait(false);
        }

        return note.Id;
    }

    private async Task BankRefundAsync(RmaAuthorization rma, decimal amount, string? iban, CancellationToken cancellationToken)
    {
        var customer = await contacts.GetByIdAsync(rma.CustomerId, cancellationToken).ConfigureAwait(false);
        var target = string.IsNullOrWhiteSpace(iban) ? customer?.Iban : iban;
        if (string.IsNullOrWhiteSpace(target))
        {
            throw RmaEngineErrors.IbanRequired();
        }

        var name = WarrantyAssembler.CustomerName(customer) ?? rma.RmaNumber;
        var format = string.Equals(rma.FiscalCountry, Invoice.JurisdictionSwitzerland, StringComparison.Ordinal) ? "sepa_pain_001_ch" : "sepa_pain_001_it";
        var meta = Meta(("iban", target), ("beneficiary", name), ("format", format), ("status", "to_pay"));
        await AddDocumentAsync(rma, RmaEngineDocumentTypes.RefundPayment, documentId: null, "RMA-" + rma.RmaNumber, amount, meta, cancellationToken).ConfigureAwait(false);
    }

    private async Task ReplaceAsync(RmaAuthorization rma, RmaSettlementPlanDto plan, CancellationToken cancellationToken)
    {
        var rows = plan.Lines.Where(l => string.Equals(l.FinancialResolution, RmaEngineResolutions.ReplacementShipment, StringComparison.Ordinal)).ToList();
        if (rows.Count == 0)
        {
            return;
        }

        var items = new List<SalesOrderLineInput>();
        var lines = await rmaLines.ListAsync(l => l.RmaId == rma.Id, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            if (!await products.AnyAsync(p => p.Id == row.ReplacementProductId, cancellationToken).ConfigureAwait(false))
            {
                throw RmaEngineErrors.ReplacementUnknown(row.Description);
            }

            items.Add(new SalesOrderLineInput(row.ReplacementProductId, row.Description, row.Quantity, UnitPrice: 0m, lines.First(l => l.Id == row.LineId).TaxRate, DiscountPercentage: 0m));
        }

        var order = await mediator.Send(
            new SaveSalesOrderCommand
            {
                ContactId = new Optional<Guid?>(rma.CustomerId),
                Date = new Optional<DateOnly?>(DateOnly.FromDateTime(clock.UtcNow)),
                Currency = new Optional<string?>(rma.Currency),
                Notes = new Optional<string?>("Replacement for return " + rma.RmaNumber),
                Items = new Optional<IReadOnlyList<SalesOrderLineInput>?>(items),
            },
            cancellationToken).ConfigureAwait(false);
        await AddDocumentAsync(rma, RmaEngineDocumentTypes.ReplacementOrder, order.Id, order.OrderNumber, 0m, Meta(("status", order.Status)), cancellationToken).ConfigureAwait(false);
    }

    private Task StoreCreditAsync(RmaAuthorization rma, RmaSettlementPlanDto plan, CancellationToken cancellationToken) =>
        plan.Lines.Any(l => string.Equals(l.FinancialResolution, RmaEngineResolutions.StoreCreditGiftCard, StringComparison.Ordinal))
            ? AddDocumentAsync(rma, RmaEngineDocumentTypes.GiftCardTransaction, documentId: null, rma.RmaNumber, plan.Totals.StoreCreditGross, Meta(("kind", "store_credit"), ("status", "credited_on_return")), cancellationToken)
            : Task.CompletedTask;

    private Task AddDocumentAsync(RmaAuthorization rma, string type, Guid? documentId, string? reference, decimal? amount, string? meta, CancellationToken cancellationToken)
    {
        var document = new RmaLinkedDocument(rma.Id, type, reference, meta);
        document.AssignTenant(tenants.TenantId);
        document.Link(lineId: null, documentId, amount);
        return documents.AddAsync(document, cancellationToken);
    }
}
