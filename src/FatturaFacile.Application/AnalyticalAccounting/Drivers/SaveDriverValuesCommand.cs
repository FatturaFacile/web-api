// <copyright file="SaveDriverValuesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Sets the values of an allocation driver for one month: a value that exists is changed, a new one is created.</summary>
public sealed record SaveDriverValuesCommand : ICommand<IReadOnlyList<DriverValueDto>>, ITransactionalRequest
{
    /// <summary>Gets the driver.</summary>
    public Guid DriverId { get; init; }

    /// <summary>Gets the month, as "yyyy-MM".</summary>
    public Optional<string?> PeriodKey { get; init; }

    /// <summary>Gets the values, at least one.</summary>
    public Optional<IReadOnlyList<DriverValueInput>?> Values { get; init; }
}
