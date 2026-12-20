// <copyright file="PagoPaInstallmentDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>One installment of a plan, before it is numbered.</summary>
/// <param name="AmountCents">The amount, in cents.</param>
/// <param name="DueDate">The due date.</param>
public sealed record PagoPaInstallmentDraft(long AmountCents, DateOnly DueDate);
