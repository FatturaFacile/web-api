// <copyright file="RecordMeterReadingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Meters;

/// <summary>Records a cumulative meter reading of an asset (Laravel "StoreMeterReadingRequest").</summary>
public sealed record RecordMeterReadingCommand : ICommand<AssetMeterReadingDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the meter: up to 40 lowercase letters, digits and underscores.</summary>
    public Optional<string?> MeterCode { get; init; }

    /// <summary>Gets the cumulative reading (zero or more, two decimals); it cannot be lower than the previous reading of the meter.</summary>
    public Optional<decimal?> ReadingValue { get; init; }

    /// <summary>Gets when the meter was read, not in the future; now when left out.</summary>
    public Optional<DateTime?> ReadAt { get; init; }

    /// <summary>Gets the notes (up to 1000 characters).</summary>
    public Optional<string?> Notes { get; init; }
}
