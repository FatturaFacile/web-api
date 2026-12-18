// <copyright file="CreateRpLocalHolidayCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Records a local holiday of the tenant.</summary>
public sealed record CreateRpLocalHolidayCommand : ICommand<RpLocalHolidayDto>, ITransactionalRequest
{
    /// <summary>Gets the country.</summary>
    public Optional<string?> Country { get; init; }

    /// <summary>Gets the canton or province.</summary>
    public Optional<string?> RegionCode { get; init; }

    /// <summary>Gets the municipality.</summary>
    public Optional<string?> Municipality { get; init; }

    /// <summary>Gets the month.</summary>
    public Optional<int?> Month { get; init; }

    /// <summary>Gets the day of the month.</summary>
    public Optional<int?> Day { get; init; }

    /// <summary>Gets the year.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the fraction of the day off.</summary>
    public Optional<decimal?> DayFraction { get; init; }
}
