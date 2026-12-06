// <copyright file="SaveCustomsTaricCodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.CustomsTaric;

/// <summary>
/// Creates a customs tariff code ("POST /api/v1/catalog/customs-taric-codes") or updates the supplied fields of one
/// ("PUT|PATCH /api/v1/catalog/customs-taric-codes/{id}"), like Laravel "StoreCustomsTaricCodeRequest".
/// </summary>
/// <param name="Id">The code to update, or <see langword="null"/> to create one.</param>
public sealed record SaveCustomsTaricCodeCommand(Guid? Id = null) : ICommand<CustomsTaricCodeDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the code: 6, 8 or 10 digits (required on creation, unique among all rows).
    /// </summary>
    public Optional<string?> Code { get; init; }

    /// <summary>
    /// Gets the level: "HS6", "CN8" or "TARIC10"; derived from the code when missing.
    /// </summary>
    public Optional<string?> Level { get; init; }

    /// <summary>
    /// Gets the two-digit chapter; derived from the code when missing.
    /// </summary>
    public Optional<string?> Chapter { get; init; }

    /// <summary>
    /// Gets the descriptions by locale (required on creation, at least one entry).
    /// </summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Description { get; init; }

    /// <summary>
    /// Gets the supplementary unit (at most 255 characters).
    /// </summary>
    public Optional<string?> SupplementaryUnit { get; init; }

    /// <summary>
    /// Gets the free notes on the duty rate.
    /// </summary>
    public Optional<string?> DutyRateNotes { get; init; }

    /// <summary>
    /// Gets a value indicating whether the code is in use.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>
    /// Gets the first day of validity ("Y-m-d").
    /// </summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>
    /// Gets the last day of validity ("Y-m-d"); it needs a first day and cannot precede it.
    /// </summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>
    /// Gets the ad valorem duty rate in percent (0 to 1000).
    /// </summary>
    public Optional<decimal?> DutyRatePercent { get; init; }

    /// <summary>
    /// Gets the specific duty amount (not negative); it needs a currency.
    /// </summary>
    public Optional<decimal?> DutySpecificAmount { get; init; }

    /// <summary>
    /// Gets the three-letter currency of the specific duty.
    /// </summary>
    public Optional<string?> DutySpecificCurrency { get; init; }

    /// <summary>
    /// Gets the unit of the specific duty (at most 20 characters).
    /// </summary>
    public Optional<string?> DutySpecificUnit { get; init; }

    /// <summary>
    /// Gets the tariff measures; when supplied they replace the stored ones.
    /// </summary>
    public Optional<IReadOnlyList<TaricMeasureInput>?> Measures { get; init; }
}
