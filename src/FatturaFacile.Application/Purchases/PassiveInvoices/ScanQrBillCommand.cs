// <copyright file="ScanQrBillCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Records a Swiss QR-bill as a received document ("POST /api/v1/purchases/passive-invoices/scan-qr-bill"): the same bill
/// (account, reference, amount, currency, creditor and message) is booked once, however often it is scanned.
/// </summary>
/// <param name="QrPayload">The text of the QR code.</param>
/// <param name="TotalTax">The deductible VAT of the bill (a QR-bill does not state it), or <see langword="null"/>.</param>
/// <param name="ExchangeRate">The rate to the accounting currency, or <see langword="null"/>.</param>
public sealed record ScanQrBillCommand(string? QrPayload, decimal? TotalTax, decimal? ExchangeRate) : ICommand<QrBillScanResult>, ITransactionalRequest;
