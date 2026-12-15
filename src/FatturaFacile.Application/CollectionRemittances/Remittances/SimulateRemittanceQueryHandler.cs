// <copyright file="SimulateRemittanceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollectionRemittances;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Handles <see cref="SimulateRemittanceQuery"/>.</summary>
/// <param name="planner">The planner.</param>
public sealed class SimulateRemittanceQueryHandler(RemittancePlanner planner) : IRequestHandler<SimulateRemittanceQuery, RemittanceSimulationDto>
{
    /// <inheritdoc/>
    public Task<RemittanceSimulationDto> Handle(SimulateRemittanceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CreditLineImpactDto? Impact(BankCreditLine? line, decimal advance)
    {
        if (line is null)
        {
            return null;
        }

        var used = line.UtilizedAmount + advance;
        var percentage = line.GrantedLimitAmount > 0m ? Math.Round(used * 100m / line.GrantedLimitAmount, 1, MidpointRounding.AwayFromZero) : 0m;
        return new CreditLineImpactDto(line.Id, line.GrantedLimitAmount, line.UtilizedAmount, used, line.GrantedLimitAmount - used, percentage, TrafficLights.ForPercentage(percentage), used > line.GrantedLimitAmount);
    }

    private async Task<RemittanceSimulationDto> HandleCoreAsync(SimulateRemittanceQuery request, CancellationToken cancellationToken)
    {
        var plan = await planner.PlanAsync(request.Input, 0, cancellationToken).ConfigureAwait(false);
        var impact = Impact(plan.CreditLine, plan.AdvanceAmount);
        return new RemittanceSimulationDto(
            plan.AccountingMode,
            plan.Currency,
            plan.Entries.Count,
            plan.TotalAmount,
            plan.AdvancePercentage,
            plan.AdvanceAmount,
            plan.Interest,
            plan.Commission,
            impact,
            plan.Errors,
            plan.Errors.Count == 0 && impact is not { Exceeds: true });
    }
}
