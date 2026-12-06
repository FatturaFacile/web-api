// <copyright file="GetSalesTargetAttainmentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Handles <see cref="GetSalesTargetAttainmentQuery"/> (Laravel "SalesCommissionService::attainment"): for each target touching
/// the period, the net sales of the agent or of the agents of the team in the period and the currency of the target. A credit
/// note counts against the target. The attainment is empty when the goal is not positive.
/// </summary>
/// <param name="guard">The commission access guard.</param>
/// <param name="targets">The target repository.</param>
/// <param name="teams">The team repository.</param>
/// <param name="representatives">The representative repository.</param>
/// <param name="invoiceReader">The invoice reader of the commissions.</param>
public sealed class GetSalesTargetAttainmentQueryHandler(
    CommissionAccessGuard guard,
    IRepository<SalesTarget> targets,
    IRepository<SalesTeam> teams,
    IRepository<SalesRepresentative> representatives,
    CommissionInvoices invoiceReader)
    : IRequestHandler<GetSalesTargetAttainmentQuery, IReadOnlyList<SalesTargetAttainmentDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SalesTargetAttainmentDto>> Handle(GetSalesTargetAttainmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task<IReadOnlyList<SalesTargetAttainmentDto>> HandleCoreAsync(GetSalesTargetAttainmentQuery request, CancellationToken cancellationToken)
    {
        _ = CommissionPeriodRules.TryParseDate(request.From, out var from);
        _ = CommissionPeriodRules.TryParseDate(request.To, out var to);
        var isManager = await guard.IsManagerAsync(cancellationToken).ConfigureAwait(false);
        var own = isManager ? null : await guard.FindOwnRepresentativeAsync(cancellationToken).ConfigureAwait(false);
        var touching = (await targets.ListAsync(t => t.PeriodEnd >= from && t.PeriodStart <= to, cancellationToken).ConfigureAwait(false))
            .OrderBy(t => t.PeriodStart)
            .ToList();
        var allTeams = (await teams.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        var allRepresentatives = await representatives.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var names = allRepresentatives.ToDictionary(r => r.Id, r => r.Name);
        var rows = new List<SalesTargetAttainmentDto>();
        foreach (var target in touching)
        {
            var team = target.SalesTeamId is { } teamId && allTeams.TryGetValue(teamId, out var found) ? found : null;
            var ownerId = team?.Id ?? target.SalesRepresentativeId;
            if (!isManager && (own is null || (ownerId != own.Id && ownerId != own.SalesTeamId)))
            {
                continue;
            }

            List<Guid> agentIds = [];
            if (team is not null)
            {
                agentIds.AddRange(allRepresentatives.Where(r => r.SalesTeamId == team.Id).Select(r => r.Id));
            }
            else if (target.SalesRepresentativeId is { } agent)
            {
                agentIds.Add(agent);
            }

            var actual = await invoiceReader.NetSalesAsync(agentIds, target.PeriodStart, target.PeriodEnd, target.Currency, cancellationToken).ConfigureAwait(false);
            var goal = target.TargetAmount;
            var ownerName = team?.Name ?? (target.SalesRepresentativeId is { } representativeId && names.TryGetValue(representativeId, out var name) ? name : null);
            rows.Add(new SalesTargetAttainmentDto(
                target.Id,
                team is null ? "agent" : "team",
                ownerId,
                ownerName,
                target.PeriodStart,
                target.PeriodEnd,
                target.Currency,
                goal,
                Round(actual),
                goal > 0m ? Round(actual * 100m / goal) : null));
        }

        return rows;
    }
}
