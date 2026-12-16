// <copyright file="PlanInstallmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.PaymentPlans;

/// <summary>An installment of a payment plan; it is also the shape the installments are stored in.</summary>
/// <param name="DueDate">The day the installment falls due.</param>
/// <param name="Amount">The amount.</param>
public sealed record PlanInstallmentDto(DateOnly DueDate, decimal Amount);
