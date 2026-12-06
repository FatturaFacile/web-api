// <copyright file="SalesCommission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The commission a sales representative earns on one invoice (table "sales_commissions"). It accrues once per invoice with
/// the rate of the representative at that moment, joins a statement, and follows the statement through approval and payment.
/// A credit note gives a negative commission.
/// </summary>
public sealed class SalesCommission : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a commission that accrued and waits for a statement.
    /// </summary>
    public const string StatusAccrued = "accrued";

    /// <summary>
    /// The status of a commission whose statement was approved.
    /// </summary>
    public const string StatusApproved = "approved";

    /// <summary>
    /// The status of a commission whose statement was paid.
    /// </summary>
    public const string StatusPaid = "paid";

    /// <summary>
    /// Initializes a new instance of the <see cref="SalesCommission"/> class, accrued.
    /// </summary>
    /// <param name="salesRepresentativeId">The representative that earns the commission.</param>
    /// <param name="invoiceId">The invoice the commission is earned on.</param>
    /// <param name="baseAmount">The net amount of the invoice (negative for a credit note).</param>
    /// <param name="commissionRate">The commission rate, in percent.</param>
    public SalesCommission(Guid salesRepresentativeId, Guid invoiceId, decimal baseAmount, decimal commissionRate)
    {
        SalesRepresentativeId = salesRepresentativeId;
        InvoiceId = invoiceId;
        BaseAmount = baseAmount;
        CommissionRate = commissionRate;
        CommissionAmount = Calculate(baseAmount, commissionRate);
        Status = StatusAccrued;
    }

    private SalesCommission()
    {
        Status = StatusAccrued;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the representative that earns the commission.
    /// </summary>
    public Guid SalesRepresentativeId { get; }

    /// <summary>
    /// Gets the sales order of the commission, when it is tied to one rather than to an invoice.
    /// </summary>
    public Guid? SalesOrderId { get; }

    /// <summary>
    /// Gets the invoice the commission is earned on.
    /// </summary>
    public Guid? InvoiceId { get; }

    /// <summary>
    /// Gets the net amount the commission is computed on.
    /// </summary>
    public decimal BaseAmount { get; }

    /// <summary>
    /// Gets the commission rate, in percent.
    /// </summary>
    public decimal CommissionRate { get; }

    /// <summary>
    /// Gets the commission, rounded to two decimals.
    /// </summary>
    public decimal CommissionAmount { get; }

    /// <summary>
    /// Gets the status (see <see cref="StatusAccrued"/>).
    /// </summary>
    public string Status { get; private set; }

    /// <summary>
    /// Gets the time the commission was paid.
    /// </summary>
    public DateTime? PaidAt { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; }

    /// <summary>
    /// Gets the statement that holds the commission.
    /// </summary>
    public Guid? CommissionStatementId { get; private set; }

    /// <summary>
    /// Computes a commission: the base times the rate over one hundred, rounded to two decimals away from zero.
    /// </summary>
    /// <param name="baseAmount">The net amount.</param>
    /// <param name="commissionRate">The rate, in percent.</param>
    /// <returns>The commission.</returns>
    public static decimal Calculate(decimal baseAmount, decimal commissionRate) =>
        Math.Round(baseAmount * commissionRate / 100m, 2, MidpointRounding.AwayFromZero);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Puts the commission in a statement.
    /// </summary>
    /// <param name="statementId">The statement.</param>
    public void JoinStatement(Guid statementId) => CommissionStatementId = statementId;

    /// <summary>
    /// Marks the commission approved with its statement.
    /// </summary>
    public void Approve() => Status = StatusApproved;

    /// <summary>
    /// Marks the commission paid with its statement.
    /// </summary>
    /// <param name="at">The time of the payment.</param>
    public void MarkPaid(DateTime at)
    {
        Status = StatusPaid;
        PaidAt = at;
    }
}
