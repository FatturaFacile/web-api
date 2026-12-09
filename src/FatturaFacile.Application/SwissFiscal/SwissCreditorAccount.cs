// <copyright file="SwissCreditorAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// The account a payment slip is paid to, with the reference that goes with it.
/// </summary>
/// <param name="Iban">The IBAN or QR-IBAN without spaces.</param>
/// <param name="ReferenceType">QRR, SCOR or NON.</param>
/// <param name="Reference">The reference, empty for NON.</param>
public sealed record SwissCreditorAccount(string Iban, string ReferenceType, string Reference);
