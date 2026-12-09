// <copyright file="InvoiceMatchGrIrLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// A line of a journal entry of the GR/IR accounting of a matching run.
/// </summary>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="DebitAmount">The debit amount.</param>
/// <param name="CreditAmount">The credit amount.</param>
/// <param name="Description">The description of the line.</param>
public sealed record InvoiceMatchGrIrLineDto(string AccountCode, string AccountName, string DebitAmount, string CreditAmount, string? Description);
