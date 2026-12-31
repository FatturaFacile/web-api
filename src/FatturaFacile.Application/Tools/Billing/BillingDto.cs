// <copyright file="BillingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>A calculated invoice or quote.</summary>
/// <param name="Issues">What is missing or wrong, see <see cref="BillingIssues"/> and the codes of the payment slip.</param>
/// <param name="LineAmounts">The net amount of each line in the order entered.</param>
/// <param name="VatRows">The VAT per rate.</param>
/// <param name="NetTotal">The total without VAT.</param>
/// <param name="TaxTotal">The total VAT.</param>
/// <param name="Total">The total to pay.</param>
/// <param name="DueDate">The day to pay by, or until which a quote is valid.</param>
/// <param name="ReferenceType">"QRR", "SCOR" or "NON".</param>
/// <param name="Reference">The payment reference as printed.</param>
/// <param name="Payload">The content of the Swiss QR code of an unpaid invoice without issues.</param>
/// <param name="FileName">The name of the PDF file.</param>
public sealed record BillingDto(
    IReadOnlyList<string> Issues,
    IReadOnlyList<decimal?> LineAmounts,
    IReadOnlyList<BillingVatDto> VatRows,
    decimal NetTotal,
    decimal TaxTotal,
    decimal Total,
    DateOnly? DueDate,
    string ReferenceType,
    string Reference,
    string? Payload,
    string FileName);
