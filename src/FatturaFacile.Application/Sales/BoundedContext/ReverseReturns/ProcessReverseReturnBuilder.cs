// <copyright file="ProcessReverseReturnBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.ReverseReturns;

/// <summary>
/// Builds a reverse logistics return (Laravel "ProcessReverseLogisticsReturnHandler"): grades the returned goods, decides their
/// disposition, applies the Art. 26 DPR 633/72 rule (the VAT is recoverable within 365 days of the invoice) and issues the
/// credit note that the return refers to.
/// </summary>
/// <param name="documents">The document repository, where the credit note is added.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class ProcessReverseReturnBuilder(IRepository<SbcDdtInvoice> documents, ITenantCalendar calendar)
    : ISbcRecordBuilder<ProcessReverseReturnCommand, SbcReverseLogisticsReturn>
{
    /// <summary>
    /// The number of days after the invoice during which the VAT of a credit note is recoverable.
    /// </summary>
    public const int VatRecoveryDays = 365;

    private const int DefaultInvoiceAgeDays = 45;
    private const decimal DefaultNet = 1200m;
    private const decimal DefaultVatRate = 22m;

    /// <summary>
    /// Gets the default inventory disposition of a condition grade.
    /// </summary>
    /// <param name="grade">The condition grade.</param>
    /// <returns>The disposition code.</returns>
    public static string DispositionOf(string grade) => grade switch
    {
        BStockConditionGrades.GradeALikeNew => "restock_a",
        BStockConditionGrades.GradeBRefurbished => "b_stock_outlet",
        BStockConditionGrades.GradeCSalvage => "supplier_claim",
        _ => "scrap",
    };

    /// <inheritdoc/>
    public Task<SbcReverseLogisticsReturn> BuildAsync(ProcessReverseReturnCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return BuildCoreAsync(command, cancellationToken);
    }

    private async Task<SbcReverseLogisticsReturn> BuildCoreAsync(ProcessReverseReturnCommand command, CancellationToken cancellationToken)
    {
        var currency = (command.Currency.Value ?? "EUR").ToUpperInvariant();
        var grade = command.BStockGrade.Value!;
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var invoiceDate = command.OriginalInvoiceDate.Value ?? today.AddDays(-DefaultInvoiceAgeDays);
        var age = Math.Max(0, today.DayNumber - invoiceDate.DayNumber);
        var recoverable = age <= VatRecoveryDays;
        var net = SbcMoney.ToCents(SbcMoney.Normalize(command.ReturnNetAmount.Value ?? DefaultNet));
        var vat = SbcMoney.ToCents(SbcMoney.Percentage(net, recoverable ? command.VatRatePct.Value ?? DefaultVatRate : 0m));
        var gross = SbcMoney.ToCents(SbcMoney.Normalize(net + vat));
        var crossShipping = command.IsAdvanceCrossShipping.Value ?? false;
        var creditNote = new SbcDdtInvoice
        {
            DossierId = command.DossierId.Value,
            RelatedDocumentId = command.OriginalInvoiceId.Value,
            DocumentKind = "credit_note",
            DocumentNumber = SbcCodes.Next("NC-RMA-", 6),
            SdiDocType = "TD04",
            Currency = currency,
            TotalNet = net,
            TotalTax = vat,
            TotalGross = gross,
            IssueDate = today,
            Status = "issued",
        };
        await documents.AddAsync(creditNote, cancellationToken).ConfigureAwait(false);
        return new SbcReverseLogisticsReturn
        {
            DossierId = command.DossierId.Value,
            OriginalInvoiceId = command.OriginalInvoiceId.Value,
            CreditNoteDocumentId = creditNote.Id,
            RmaNumber = command.RmaNumber.Value ?? SbcCodes.Next("RMA-", 6),
            ReturnReason = command.ReturnReason.Value!,
            IsAdvanceCrossShipping = crossShipping,
            ReplacementShipmentRef = crossShipping ? command.ReplacementShipmentRef.Value ?? SbcCodes.Next("XSHIP-", 6) : null,
            BStockGrade = grade,
            InventoryDisposition = command.InventoryDisposition.Value ?? DispositionOf(grade),
            OriginalInvoiceDate = invoiceDate,
            DaysSinceInvoice = age,
            Art26Dpr63372VatRecoverable = recoverable,
            Art26ComplianceNote = recoverable
                ? "Art. 26 c.2 DPR 633/72 compliant: VAT recovery permitted (<= 365 days)."
                : "Art. 26 c.3 DPR 633/72 limit (> 365 days): Net-only commercial credit note without VAT recovery.",
            ReturnNetAmount = net,
            ReturnVatAmount = vat,
            CreditNoteGrossAmount = gross,
            Currency = currency,
            Status = "credit_note_issued",
        };
    }
}
