// <copyright file="PaymentSlipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>A checked payment slip.</summary>
/// <param name="Issues">What is missing or wrong, see <see cref="PaymentSlipIssues"/>.</param>
/// <param name="ReferenceType">"QRR", "SCOR" or "NON".</param>
/// <param name="Reference">The reference as printed, empty without one.</param>
/// <param name="Payload">The content of the Swiss QR code, or <see langword="null"/> while there are issues.</param>
public sealed record PaymentSlipDto(IReadOnlyList<string> Issues, string ReferenceType, string Reference, string? Payload);
