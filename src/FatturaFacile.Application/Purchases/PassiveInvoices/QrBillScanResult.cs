// <copyright file="QrBillScanResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// The outcome of the scan endpoint.
/// </summary>
/// <param name="Scan">What is returned to the client.</param>
/// <param name="Created">Whether the bill was recorded now (answered with 201, else with 200).</param>
public sealed record QrBillScanResult(QrBillScanDto Scan, bool Created);
