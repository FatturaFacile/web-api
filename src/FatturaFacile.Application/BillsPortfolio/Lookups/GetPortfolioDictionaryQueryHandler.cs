// <copyright file="GetPortfolioDictionaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Lookups;

/// <summary>Handles <see cref="GetPortfolioDictionaryQuery"/> (Laravel "PortfolioQueries::dictionary").</summary>
/// <param name="rules">The stamp rules.</param>
/// <param name="stamps">The rule resolver.</param>
public sealed class GetPortfolioDictionaryQueryHandler(IRepository<PortfolioStampRule> rules, StampRuleResolver stamps)
    : IRequestHandler<GetPortfolioDictionaryQuery, PortfolioDictionaryDto>
{
    private static readonly ListTypeDto[] Lists =
    [
        new("DISTINTA_SCONTO", EffectStatuses.Discounted, UsesCastelletto: true, [EffectTypes.PromissoryNote, EffectTypes.AcceptedDraft]),
        new("DISTINTA_SBF", EffectStatuses.SubjectToCollection, UsesCastelletto: true, [EffectTypes.BankCheque, EffectTypes.CashierCheque, EffectTypes.PromissoryNote, EffectTypes.AcceptedDraft]),
        new("DISTINTA_DOPO_INCASSO", EffectStatuses.AfterCollection, UsesCastelletto: false, [EffectTypes.PromissoryNote, EffectTypes.AcceptedDraft]),
        new("DISTINTA_VERSAMENTO_ASSEGNI", EffectStatuses.Deposited, UsesCastelletto: false, [EffectTypes.BankCheque, EffectTypes.CashierCheque]),
    ];

    /// <inheritdoc/>
    public async Task<PortfolioDictionaryDto> Handle(GetPortfolioDictionaryQuery request, CancellationToken cancellationToken)
    {
        var countries = (await rules.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .Select(r => r.Country)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();
        var transitions = EffectDirections.All.ToDictionary(
            direction => direction,
            direction => (IReadOnlyDictionary<string, IReadOnlyList<string>>)EffectStatuses.All.ToDictionary(
                status => status,
                status => EffectStatuses.AllowedFrom(status, direction),
                StringComparer.Ordinal),
            StringComparer.Ordinal);
        return new PortfolioDictionaryDto(
            [.. EffectTypes.All.Select(t => new EffectTypeDto(t, EffectTypes.DirectionOf(t), EffectTypes.IsCheck(t), EffectTypes.BearsStampDuty(t)))],
            EffectDirections.All,
            EffectStatuses.All,
            transitions,
            Lists,
            ["BOZZA", "PRESENTATA", "ACCREDITATA", "CHIUSA"],
            ["RICHIAMO", "INSOLUTO", "PROTESTATO"],
            ["APERTO", "RIADDEBITATO", "IN_RECUPERO_LEGALE", "CHIUSO"],
            StampStatuses.All,
            ["GREEN", "AMBER", "RED"],
            await stamps.CountryAsync(cancellationToken).ConfigureAwait(false),
            countries);
    }
}
