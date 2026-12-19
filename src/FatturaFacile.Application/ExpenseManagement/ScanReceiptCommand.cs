// <copyright file="ScanReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Expenses;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Stores a receipt and reads its fields from the text of its OCR or from a text file.</summary>
/// <param name="File">The uploaded file.</param>
/// <param name="OcrText">The text the client read from the receipt.</param>
/// <param name="ExpenseReportId">The report the receipt is for.</param>
public sealed record ScanReceiptCommand(ReceiptUpload? File, string? OcrText, Guid? ExpenseReportId) : ICommand<ExpenseReceiptScanDto>;
