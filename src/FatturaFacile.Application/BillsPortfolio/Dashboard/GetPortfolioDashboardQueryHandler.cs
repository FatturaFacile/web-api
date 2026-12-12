// <copyright file="GetPortfolioDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.BillsPortfolio.Lists;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Dashboard;

/// <summary>Handles <see cref="GetPortfolioDashboardQuery"/>.</summary>
/// <param name="effects">The effects.</param>
/// <param name="dossiers">The protest cases.</param>
/// <param name="castelletto">The castelletto.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPortfolioDashboardQueryHandler(
    IRepository<PortfolioEffect> effects,
    IRepository<ProtestDossier> dossiers,
    CastellettoReader castelletto,
    IDateTimeProvider clock)
    : IRequestHandler<GetPortfolioDashboardQuery, PortfolioDashboardDto>
{
    private const int SoonDays = 30;

    private static readonly string[] Presented = [EffectStatuses.Discounted, EffectStatuses.SubjectToCollection, EffectStatuses.AfterCollection];

    private static readonly string[] Active =
    [
        EffectStatuses.InPortfolio, EffectStatuses.Endorsed, EffectStatuses.Discounted, EffectStatuses.SubjectToCollection,
        EffectStatuses.AfterCollection, EffectStatuses.Deposited,
    ];

    private static readonly string[] Closed = [EffectStatuses.Collected, EffectStatuses.Paid, EffectStatuses.Renewed, EffectStatuses.Recalled];

    /// <inheritdoc/>
    public async Task<PortfolioDashboardDto> Handle(GetPortfolioDashboardQuery request, CancellationToken cancellationToken)
    {
        var rows = await effects.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var limit = today.AddDays(SoonDays);
        var receivable = rows.Where(e => string.Equals(e.Direction, EffectDirections.Receivable, StringComparison.Ordinal)).ToList();
        var payable = rows.Where(e => string.Equals(e.Direction, EffectDirections.Payable, StringComparison.Ordinal)).ToList();
        var banks = await castelletto.AllAsync(cancellationToken).ConfigureAwait(false);
        var ceiling = banks.Sum(b => b.CeilingAmount);
        var used = banks.Sum(b => b.UsedAmount);
        var percentage = CastellettoReader.Percentage(used, ceiling);
        return new PortfolioDashboardDto
        {
            InVault = Card(receivable, e => Is(e, EffectStatuses.InPortfolio)),
            Endorsed = Card(receivable, e => Is(e, EffectStatuses.Endorsed)),
            PresentedDiscountSbf = Card(receivable, e => Presented.Contains(e.Status, StringComparer.Ordinal)),
            DepositedChecks = Card(receivable, e => Is(e, EffectStatuses.Deposited)),
            MaturingSoon = Card(receivable, e => Active.Contains(e.Status, StringComparer.Ordinal) && e.DueDate >= today && e.DueDate <= limit),
            DishonoredProtested = Card(receivable, e => EffectStatuses.IsException(e.Status)),
            PayableBills = Card(payable, e => Is(e, EffectStatuses.InPortfolio) || Is(e, EffectStatuses.Protested)),
            PayableMaturingSoon = Card(payable, e => Is(e, EffectStatuses.InPortfolio) && e.DueDate >= today && e.DueDate <= limit),
            StampIrregular = new CountCardDto(rows.Count(e => string.Equals(e.StampDutyStatus, StampStatuses.Insufficient, StringComparison.Ordinal) && !Closed.Contains(e.Status, StringComparer.Ordinal))),
            Castelletto = new CastellettoSummaryDto(ceiling, used, Math.Max(0m, ceiling - used), percentage, CastellettoLights.ForPercentage(percentage), banks),
            Cases = await CasesAsync(cancellationToken).ConfigureAwait(false),
        };
    }

    private static bool Is(PortfolioEffect effect, string status) => string.Equals(effect.Status, status, StringComparison.Ordinal);

    private static PortfolioCardDto Card(IReadOnlyList<PortfolioEffect> rows, Func<PortfolioEffect, bool> filter)
    {
        var matching = rows.Where(filter).ToList();
        return new PortfolioCardDto(matching.Count, matching.Sum(e => e.Amount));
    }

    private async Task<CasesSummaryDto> CasesAsync(CancellationToken cancellationToken)
    {
        var cases = await dossiers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var open = cases.Where(d => !string.Equals(d.RecoveryStatus, RecoveryStatuses.Closed, StringComparison.Ordinal)).ToList();
        string[] kinds = [DossierKinds.Recall, DossierKinds.Unpaid, DossierKinds.Protest];
        string[] statuses = [RecoveryStatuses.Open, RecoveryStatuses.Recharged, RecoveryStatuses.Legal, RecoveryStatuses.Closed];
        return new CasesSummaryDto(
            open.Count,
            kinds.ToDictionary(
                kind => kind,
                kind =>
                {
                    var matching = open.Where(d => string.Equals(d.Kind, kind, StringComparison.Ordinal)).ToList();
                    return new CaseKindDto(matching.Count, matching.Sum(d => d.NominalAmount), matching.Sum(d => d.TotalRechargedAmount));
                },
                StringComparer.Ordinal),
            statuses.ToDictionary(status => status, status => cases.Count(d => string.Equals(d.RecoveryStatus, status, StringComparison.Ordinal)), StringComparer.Ordinal));
    }
}
