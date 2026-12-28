// <copyright file="CalculateTeleworkQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using MediatR;

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>Handles <see cref="CalculateTeleworkQuery"/>.</summary>
/// <param name="rules">The effective-dated frontier rules.</param>
public sealed class CalculateTeleworkQueryHandler(IFrontierRulesProvider rules) : IRequestHandler<CalculateTeleworkQuery, TeleworkDto>
{
    /// <inheritdoc/>
    public Task<TeleworkDto> Handle(CalculateTeleworkQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(TeleworkCalculation.Calculate(request.Input, rules.ForYear(request.Input.Year.GetValueOrDefault())));
    }
}
