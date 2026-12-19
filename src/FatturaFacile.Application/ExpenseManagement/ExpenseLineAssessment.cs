// <copyright file="ExpenseLineAssessment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The fiscal assessment of an expense line.</summary>
/// <param name="VatRecoverableAmount">The VAT the company recovers.</param>
/// <param name="IsTraceable">True when the payment can be traced.</param>
/// <param name="IsTaxableBenefit">True when the expense is a taxable benefit of the employee.</param>
/// <param name="Violations">The violations found.</param>
public sealed record ExpenseLineAssessment(decimal VatRecoverableAmount, bool IsTraceable, bool IsTaxableBenefit, IReadOnlyList<ExpenseViolation> Violations);
