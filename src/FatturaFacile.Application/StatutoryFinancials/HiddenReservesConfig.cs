// <copyright file="HiddenReservesConfig.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The Swiss hidden reserves of a dossier.</summary>
public sealed record HiddenReservesConfig
{
    /// <summary>Gets a value indicating whether they are evaluated.</summary>
    public bool Enabled { get; init; }

    /// <summary>Gets the deferred tax rate in percent.</summary>
    public decimal? TaxRatePercent { get; init; }

    /// <summary>Gets the reserves created in the year.</summary>
    public decimal? ReservesCreated { get; init; }

    /// <summary>Gets the reserves released in the year.</summary>
    public decimal? ReservesReleased { get; init; }

    /// <summary>Gets the assets.</summary>
    public IReadOnlyList<HiddenReserveItem>? Items { get; init; }
}
