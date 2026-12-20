// <copyright file="PagoPaInstallmentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PagoPa;

/// <summary>An installment as the request sent it; every field may be absent.</summary>
/// <param name="AmountCents">The amount, in cents.</param>
/// <param name="DueDate">The due date.</param>
public sealed record PagoPaInstallmentInput(Optional<decimal?> AmountCents, Optional<DateOnly?> DueDate);
