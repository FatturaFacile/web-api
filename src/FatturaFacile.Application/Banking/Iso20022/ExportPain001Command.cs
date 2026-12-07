// <copyright file="ExportPain001Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// Exports supplier invoices to an ISO 20022 pain.001 credit transfer file ("POST /api/v1/banking/iso20022/pain001/export",
/// Laravel "ExportPain001Request").
/// </summary>
/// <param name="InvoiceIds">The supplier invoices to pay (as sent): 1 to 500 distinct ids.</param>
/// <param name="Version">The pain.001.001 version, "03" or "09"; "03" when it is not sent.</param>
/// <param name="Scheme">The payment scheme, "it" (SEPA) or "ch" (Swiss); "it" when it is not sent.</param>
/// <param name="ExecutionDate">The requested execution date (today or later), or <see langword="null"/> for today.</param>
/// <param name="BankAccountId">The bank account to debit, or <see langword="null"/> for the default one.</param>
public sealed record ExportPain001Command(IReadOnlyList<string>? InvoiceIds, string? Version, string? Scheme, DateOnly? ExecutionDate, Guid? BankAccountId)
    : ICommand<Pain001ExportDto>;
