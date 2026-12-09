// <copyright file="StatementDraftLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// A line a statement of the period would contain: the part of a ledger entry that is eligible at the end of the period and not
/// paid yet.
/// </summary>
/// <param name="EntryId">The ledger entry.</param>
/// <param name="InvoiceId">The invoice of the entry.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="Role">The role of the entry.</param>
/// <param name="AccrualBasis">The accrual basis of the entry.</param>
/// <param name="Currency">The currency of the entry.</param>
/// <param name="BaseAmount">The share of the invoice line the commission is paid on.</param>
/// <param name="Rate">The rate of the entry.</param>
/// <param name="CommissionAmount">The commission of the line.</param>
public sealed record StatementDraftLine(
    Guid EntryId,
    Guid InvoiceId,
    string? InvoiceNumber,
    DateOnly? InvoiceDate,
    string? CustomerName,
    string Role,
    string AccrualBasis,
    string Currency,
    decimal BaseAmount,
    decimal? Rate,
    decimal CommissionAmount);
