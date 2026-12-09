// <copyright file="GetEnasarcoOverviewQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.FiscalParameters;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Enasarco;

/// <summary>
/// Handles <see cref="GetEnasarcoOverviewQuery"/> (Laravel "GetEnasarcoOverviewHandler"): the yearly Enasarco and FIRR position of
/// every agent under the Italian regime, oldest profile first.
/// </summary>
/// <param name="profiles">The agent profiles.</param>
/// <param name="balances">The yearly balances.</param>
/// <param name="representatives">The sales representatives.</param>
/// <param name="parameters">The fiscal parameters.</param>
/// <param name="clock">The clock.</param>
public sealed class GetEnasarcoOverviewQueryHandler(
    IRepository<AgentProfile> profiles,
    IRepository<AgentYearBalance> balances,
    IRepository<SalesRepresentative> representatives,
    FiscalParameterResolver parameters,
    IDateTimeProvider clock)
    : IRequestHandler<GetEnasarcoOverviewQuery, EnasarcoOverviewDto>
{
    /// <inheritdoc/>
    public Task<EnasarcoOverviewDto> Handle(GetEnasarcoOverviewQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Money(decimal value) => DecimalText.Format(CommissionMath.Round(value), DecimalText.AmountScale);

    private static string? MoneyOrNull(decimal? value) => value is null ? null : Money(value.Value);

    private async Task<EnasarcoOverviewDto> HandleCoreAsync(GetEnasarcoOverviewQuery query, CancellationToken cancellationToken)
    {
        var year = QueryText.WholeNumber(query.Year) ?? clock.UtcNow.Year;
        var only = QueryText.Uuid(query.AgentProfileId);
        var filtered = QueryText.Clean(query.AgentProfileId) is not null;
        var found = await profiles.ListAsync(p => !filtered || p.Id == only, cancellationToken).ConfigureAwait(false);
        var italian = found
            .Where(AgentFiscalRules.IsItalianRegime)
            .OrderBy(p => p.CreatedAt)
            .ThenBy(p => p.Id.ToString(), StringComparer.Ordinal)
            .ToList();
        var profileIds = italian.ConvertAll(p => p.Id);
        var yearBalances = profileIds.Count == 0
            ? []
            : await balances.ListAsync(b => b.Year == year && profileIds.Contains(b.AgentProfileId), cancellationToken).ConfigureAwait(false);
        var representativeIds = italian.Select(p => p.SalesRepresentativeId).Distinct().ToList();
        var people = representativeIds.Count == 0
            ? []
            : await representatives.ListAsync(r => representativeIds.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        var rows = new List<EnasarcoOverviewRowDto>();
        foreach (var profile in italian)
        {
            var mandate = AgentFiscalRules.MandateOf(profile);
            var balance = yearBalances.FirstOrDefault(b => b.AgentProfileId == profile.Id);
            var massimale = await parameters.ValueOrNullAsync(FiscalParameterCodes.EnasarcoMassimale, mandate, year, cancellationToken).ConfigureAwait(false);
            var minimale = await parameters.ValueOrNullAsync(FiscalParameterCodes.EnasarcoMinimale, mandate, year, cancellationToken).ConfigureAwait(false);
            var baseYtd = balance?.EnasarcoBaseYtd ?? 0m;
            var agentYtd = balance?.EnasarcoAgentYtd ?? 0m;
            var companyYtd = balance?.EnasarcoCompanyYtd ?? 0m;
            var contribution = agentYtd + companyYtd;
            rows.Add(new EnasarcoOverviewRowDto(
                profile.Id,
                people.FirstOrDefault(r => r.Id == profile.SalesRepresentativeId)?.Name,
                mandate,
                year,
                Money(balance?.CommissionYtd ?? 0m),
                Money(baseYtd),
                Money(agentYtd),
                Money(companyYtd),
                MoneyOrNull(massimale),
                massimale is { } ceiling ? Money(Math.Max(0m, ceiling - baseYtd)) : null,
                massimale is { } reached && baseYtd >= reached,
                MoneyOrNull(minimale),
                minimale is { } floor && contribution >= floor,
                minimale is { } missing ? Money(Math.Max(0m, missing - contribution)) : null,
                Money(balance?.FirrYtd ?? 0m),
                profile.FirrEnabled));
        }

        return new EnasarcoOverviewDto(rows, year);
    }
}
