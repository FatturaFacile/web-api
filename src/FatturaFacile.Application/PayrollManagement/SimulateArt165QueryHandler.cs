// <copyright file="SimulateArt165QueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SimulateArt165Query"/>.</summary>
/// <param name="statements">The statements.</param>
public sealed class SimulateArt165QueryHandler(FrontierStatements statements)
    : IRequestHandler<SimulateArt165Query, FrontierStatementDto>
{
    /// <inheritdoc/>
    public Task<FrontierStatementDto> Handle(SimulateArt165Query request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var input = new Art165Input(
            Regime: PayrollFrontierRegimes.New,
            GrossChf: request.GrossIncomeChf!.Value,
            SocialChf: request.SocialContributionsChf!.Value,
            SwissTaxPaidChf: request.SwissTaxPaidChf!.Value,
            Rate: request.ExchangeRate!.Value)
        {
            OtherIncomeEur = request.OtherIncomeEur ?? 0m,
        };
        return Task.FromResult(statements.Simulate(request.Year!.Value, input));
    }
}
