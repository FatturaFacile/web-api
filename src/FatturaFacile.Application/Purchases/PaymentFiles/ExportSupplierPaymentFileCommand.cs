// <copyright file="ExportSupplierPaymentFileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.PaymentFiles;

/// <summary>
/// Exports supplier invoices to an ISO 20022 pain.001 file ("POST /api/v1/purchases/export-pain001").
/// </summary>
/// <param name="InvoiceIds">The invoices to pay (as sent); at least one.</param>
/// <param name="Format">The file format: "sepa_pain_001_it" or "iso_pain_001_ch".</param>
/// <param name="ExecutionDate">The requested execution date, or <see langword="null"/>.</param>
/// <param name="BankAccountId">The treasury bank account to debit, or <see langword="null"/> for the default one.</param>
public sealed record ExportSupplierPaymentFileCommand(IReadOnlyList<string>? InvoiceIds, string? Format, DateOnly? ExecutionDate, Guid? BankAccountId)
    : ICommand<SupplierPaymentFileDto>;
