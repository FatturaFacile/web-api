// <copyright file="SupplierPaymentFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Purchases.PaymentFiles;

/// <summary>
/// An ISO 20022 pain.001 payment file generated for supplier invoices. The Laravel treasury module that builds it is not
/// ported: this shape is inferred from the endpoint contract (the exported batch and the XML).
/// </summary>
/// <param name="BatchId">The payment batch the invoices were exported in.</param>
/// <param name="Format">The requested format.</param>
/// <param name="FileName">The suggested file name.</param>
/// <param name="Xml">The pain.001 document.</param>
/// <param name="TotalAmount">The total of the payments in the file.</param>
/// <param name="PaymentsCount">The number of payments in the file.</param>
public sealed record SupplierPaymentFileDto(
    Guid BatchId,
    string Format,
    string FileName,
    string Xml,
    [property: FixedScaleDecimal(2)] decimal TotalAmount,
    int PaymentsCount);
