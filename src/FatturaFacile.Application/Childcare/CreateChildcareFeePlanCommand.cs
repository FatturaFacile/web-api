// <copyright file="CreateChildcareFeePlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Creates a fee plan.</summary>
/// <param name="Name">Name.</param>
/// <param name="Basis">Basis.</param>
/// <param name="Amount">Fee.</param>
/// <param name="MealAmount">Meal price.</param>
/// <param name="TaxRate">Tax rate.</param>
/// <param name="Currency">Currency.</param>
public sealed record CreateChildcareFeePlanCommand(string? Name, string? Basis, decimal? Amount, decimal? MealAmount, decimal? TaxRate, string? Currency) : IRequest<ChildcareFeePlanDto>;
