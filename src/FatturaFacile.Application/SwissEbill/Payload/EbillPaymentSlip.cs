// <copyright file="EbillPaymentSlip.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// The payment data of the Swiss QR-bill of an invoice that the eBill repeats.
/// </summary>
/// <param name="Iban">The creditor account.</param>
/// <param name="ReferenceType">QRR, SCOR or NON.</param>
/// <param name="Reference">The reference, empty for NON.</param>
/// <param name="Name">The creditor name.</param>
/// <param name="Street">The street with the building number, empty when unknown.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The town.</param>
/// <param name="Country">The two-letter country.</param>
public sealed record EbillPaymentSlip(
    string Iban,
    string ReferenceType,
    string Reference,
    string Name,
    string Street,
    string PostalCode,
    string City,
    string Country);
