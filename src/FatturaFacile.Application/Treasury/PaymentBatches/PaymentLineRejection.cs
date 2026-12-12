// <copyright file="PaymentLineRejection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// The reason the bank gave for rejecting a payment.
/// </summary>
/// <param name="Code">The ISO 20022 reason code, "RJCT" when the bank gave none.</param>
/// <param name="Info">The additional information of the bank, if any.</param>
public sealed record PaymentLineRejection(string Code, string? Info);
