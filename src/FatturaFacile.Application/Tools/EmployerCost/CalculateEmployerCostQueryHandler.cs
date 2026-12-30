// <copyright file="CalculateEmployerCostQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using MediatR;

namespace FatturaFacile.Application.Tools.EmployerCost;

/// <summary>Handles <see cref="CalculateEmployerCostQuery"/>.</summary>
/// <param name="rules">The effective-dated frontier rules.</param>
public sealed class CalculateEmployerCostQueryHandler(IFrontierRulesProvider rules)
    : IRequestHandler<CalculateEmployerCostQuery, EmployerCostDto>
{
    /// <inheritdoc/>
    public Task<EmployerCostDto> Handle(CalculateEmployerCostQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(EmployerCostCalculation.Calculate(request.Input, rules.ForYear(request.Input.Year.GetValueOrDefault())));
    }
}
