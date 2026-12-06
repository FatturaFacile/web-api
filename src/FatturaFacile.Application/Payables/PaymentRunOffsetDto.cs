// <copyright file="PaymentRunOffsetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A credit note offset against an invoice.
/// </summary>
/// <param name="DebitItemId">The invoice.</param>
/// <param name="CreditItemId">The credit note.</param>
/// <param name="Amount">The amount offset.</param>
public sealed record PaymentRunOffsetDto(Guid DebitItemId, Guid CreditItemId, string Amount);
