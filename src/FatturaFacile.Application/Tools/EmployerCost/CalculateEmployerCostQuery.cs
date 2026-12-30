// <copyright file="CalculateEmployerCostQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.EmployerCost;

/// <summary>Estimates what an employee costs; nothing is stored.</summary>
/// <param name="Input">The input.</param>
public sealed record CalculateEmployerCostQuery(EmployerCostInput Input) : IRequest<EmployerCostDto>;
