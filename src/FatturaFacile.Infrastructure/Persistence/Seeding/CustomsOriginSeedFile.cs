// <copyright file="CustomsOriginSeedFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>The embedded file "customs-origin-reference.json".</summary>
public sealed record CustomsOriginSeedFile
{
    /// <summary>Gets the free trade agreements.</summary>
    public IReadOnlyList<TradeAgreementSeed> Agreements { get; init; } = [];

    /// <summary>Gets the customs tariff codes.</summary>
    public IReadOnlyList<TaricCodeSeed> TaricCodes { get; init; } = [];
}
