// <copyright file="InvoiceEbillDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Payload;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// What the invoice screen needs about eBill.
/// </summary>
/// <param name="Transmissions">The transmissions with their timeline, newest first.</param>
/// <param name="Violations">The pre-flight check.</param>
/// <param name="CanSend">Whether the invoice can be sent now.</param>
public sealed record InvoiceEbillDto(
    IReadOnlyList<EbillTransmissionDto> Transmissions,
    IReadOnlyList<EbillViolation> Violations,
    bool CanSend);
