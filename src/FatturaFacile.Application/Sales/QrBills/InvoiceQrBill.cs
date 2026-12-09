// <copyright file="InvoiceQrBill.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Strategies.Swiss;

namespace FatturaFacile.Application.Sales.QrBills;

/// <summary>
/// A valid Swiss QR-bill of an invoice.
/// </summary>
/// <param name="Request">The data of the payment slip.</param>
/// <param name="Payload">The SPC payload of the code.</param>
/// <param name="Modules">The modules of the code.</param>
public sealed record InvoiceQrBill(SwissQrBillRequest Request, string Payload, QrCodeMatrix Modules);
