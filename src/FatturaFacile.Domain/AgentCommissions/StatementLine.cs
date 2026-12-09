// <copyright file="StatementLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// One line of a commission statement (table "agc_statement_lines"): the part of a ledger entry that the statement pays, with the
/// invoice and the customer as they were when the statement was drawn up.
/// </summary>
public sealed class StatementLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest invoice number.</summary>
    public const int InvoiceNumberMaxLength = 60;

    /// <summary>Longest customer name.</summary>
    public const int CustomerNameMaxLength = 190;

    /// <summary>
    /// Initializes a new instance of the <see cref="StatementLine"/> class.
    /// </summary>
    /// <param name="statementId">The statement.</param>
    /// <param name="entryId">The ledger entry the line pays.</param>
    /// <param name="invoiceId">The invoice of the entry.</param>
    /// <param name="role">The role of the entry, one of <see cref="EntryRoles"/>.</param>
    /// <param name="accrualBasis">The accrual basis of the entry, one of <see cref="AccrualBases"/>.</param>
    /// <param name="commissionAmount">The commission paid by the line, negative for a clawback.</param>
    public StatementLine(Guid statementId, Guid entryId, Guid invoiceId, string role, string accrualBasis, decimal commissionAmount)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(role);
        ArgumentException.ThrowIfNullOrWhiteSpace(accrualBasis);
        StatementId = statementId;
        EntryId = entryId;
        InvoiceId = invoiceId;
        Role = role;
        AccrualBasis = accrualBasis;
        CommissionAmount = commissionAmount;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the statement.</summary>
    public Guid StatementId { get; }

    /// <summary>Gets the ledger entry the line pays.</summary>
    public Guid EntryId { get; }

    /// <summary>Gets the invoice of the entry.</summary>
    public Guid InvoiceId { get; }

    /// <summary>Gets the number of the invoice.</summary>
    public string? InvoiceNumber { get; private set; }

    /// <summary>Gets the date of the invoice.</summary>
    public DateOnly? InvoiceDate { get; private set; }

    /// <summary>Gets the name of the customer.</summary>
    public string? CustomerName { get; private set; }

    /// <summary>Gets the role of the entry.</summary>
    public string Role { get; }

    /// <summary>Gets the accrual basis of the entry.</summary>
    public string AccrualBasis { get; }

    /// <summary>Gets the share of the invoice line that the commission of the line is paid on.</summary>
    public decimal BaseAmount { get; private set; }

    /// <summary>Gets the rate of the entry, in percent.</summary>
    public decimal? Rate { get; private set; }

    /// <summary>Gets the commission paid by the line.</summary>
    public decimal CommissionAmount { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Stores the invoice and the customer as printed on the statement.</summary>
    /// <param name="invoiceNumber">The number of the invoice.</param>
    /// <param name="invoiceDate">The date of the invoice.</param>
    /// <param name="customerName">The name of the customer.</param>
    public void SetInvoice(string? invoiceNumber, DateOnly? invoiceDate, string? customerName)
    {
        InvoiceNumber = invoiceNumber is { Length: > InvoiceNumberMaxLength } ? invoiceNumber[..InvoiceNumberMaxLength] : invoiceNumber;
        InvoiceDate = invoiceDate;
        CustomerName = customerName is { Length: > CustomerNameMaxLength } ? customerName[..CustomerNameMaxLength] : customerName;
    }

    /// <summary>Stores the base and the rate of the line.</summary>
    /// <param name="baseAmount">The base amount.</param>
    /// <param name="rate">The rate, when the entry has one.</param>
    public void SetAmounts(decimal baseAmount, decimal? rate)
    {
        BaseAmount = baseAmount;
        Rate = rate;
    }
}
