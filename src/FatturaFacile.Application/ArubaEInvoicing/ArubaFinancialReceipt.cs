// <copyright file="ArubaFinancialReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The request Aruba created for a financial communication.</summary>
/// <param name="RequestId">The identifier of the request.</param>
/// <param name="FileId">The identifier of the file.</param>
public sealed record ArubaFinancialReceipt(string RequestId, string FileId);
