// <copyright file="ChildcareFeePlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A fee plan.</summary>
/// <param name="Id">The plan.</param>
/// <param name="Name">Name.</param>
/// <param name="Basis">Basis.</param>
/// <param name="Amount">Fee.</param>
/// <param name="MealAmount">Meal price.</param>
/// <param name="TaxRate">Tax rate.</param>
/// <param name="Currency">Currency.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareFeePlanDto(Guid Id, string Name, string Basis, decimal Amount, decimal MealAmount, decimal TaxRate, string Currency, DateTime? CreatedAt, DateTime? UpdatedAt);
