// <copyright file="WithholdingSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The settlement of the withholding taxes of a month (table "withholding_settlements", Laravel "WithholdingSettlement"): the tax
/// withheld on the supplier payments of the month, the part due with the F24 form and the due date. It is calculated, then paid.
/// </summary>
public sealed class WithholdingSettlement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The length of a currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    /// <summary>
    /// The maximum length of the status.
    /// </summary>
    public const int StatusMaxLength = 30;

    /// <summary>
    /// The day of the month after the period the F24 payment is due.
    /// </summary>
    public const int DueDay = 16;

    /// <summary>
    /// Initializes a new instance of the <see cref="WithholdingSettlement"/> class.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month (1 to 12).</param>
    /// <param name="currency">The accounting currency.</param>
    /// <exception cref="ArgumentOutOfRangeException">The month is not between 1 and 12.</exception>
    public WithholdingSettlement(int year, int month, string currency)
    {
        if (month is < 1 or > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(month), month, "The month must be between 1 and 12.");
        }

        Year = year;
        Month = month;
        Currency = CatalogText.Required(currency, CurrencyLength, nameof(currency)).ToUpperInvariant();
        var next = new DateOnly(year, month, 1).AddMonths(1);
        DueDate = new DateOnly(next.Year, next.Month, DueDay);
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the year.
    /// </summary>
    public int Year { get; }

    /// <summary>
    /// Gets the month.
    /// </summary>
    public int Month { get; }

    /// <summary>
    /// Gets the accounting currency.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Gets the label of the period, such as "2026-03".
    /// </summary>
    public string PeriodLabel => string.Create(CultureInfo.InvariantCulture, $"{Year:0000}-{Month:00}");

    /// <summary>
    /// Gets the total tax withheld in the month.
    /// </summary>
    public decimal TotalWithheld { get; private set; }

    /// <summary>
    /// Gets the part of the tax withheld that is paid with the F24 form.
    /// </summary>
    public decimal TotalF24 { get; private set; }

    /// <summary>
    /// Gets the day the F24 payment is due: the 16th of the month after the period.
    /// </summary>
    public DateOnly DueDate { get; }

    /// <summary>
    /// Gets the status (see <see cref="WithholdingSettlementStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = WithholdingSettlementStatuses.Calculated;

    /// <summary>
    /// Gets the day of the payment.
    /// </summary>
    public DateOnly? PaymentDate { get; private set; }

    /// <summary>
    /// Gets the payment entry of the ledger.
    /// </summary>
    public Guid? PaymentJournalId { get; private set; }

    /// <summary>
    /// Gets the user who calculated the settlement last.
    /// </summary>
    public Guid? CalculatedBy { get; private set; }

    /// <summary>
    /// Gets the user who paid the settlement.
    /// </summary>
    public Guid? PaidBy { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the totals of a calculation.
    /// </summary>
    /// <param name="totalWithheld">The total tax withheld.</param>
    /// <param name="totalF24">The part paid with the F24 form.</param>
    /// <param name="by">The user who calculated.</param>
    /// <exception cref="InvalidOperationException">The settlement is paid already.</exception>
    public void ApplyCalculation(decimal totalWithheld, decimal totalF24, Guid? by)
    {
        if (!string.Equals(Status, WithholdingSettlementStatuses.Calculated, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("A paid settlement cannot be calculated again.");
        }

        TotalWithheld = totalWithheld;
        TotalF24 = totalF24;
        CalculatedBy = by;
    }

    /// <summary>
    /// Marks the settlement as paid.
    /// </summary>
    /// <param name="paymentDate">The day of the payment.</param>
    /// <param name="by">The user who paid.</param>
    /// <param name="journalId">The payment entry, when one was posted.</param>
    /// <exception cref="InvalidOperationException">The settlement is not in the calculated status.</exception>
    public void MarkPaid(DateOnly paymentDate, Guid? by, Guid? journalId)
    {
        if (!string.Equals(Status, WithholdingSettlementStatuses.Calculated, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Only a calculated settlement can be paid.");
        }

        Status = WithholdingSettlementStatuses.Paid;
        PaymentDate = paymentDate;
        PaidBy = by;
        PaymentJournalId = journalId;
    }
}
