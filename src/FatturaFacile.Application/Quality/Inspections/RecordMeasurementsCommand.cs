// <copyright file="RecordMeasurementsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Stores measurements and, when complete, evaluates the inspection.</summary>
public sealed record RecordMeasurementsCommand : ICommand<InspectionDto>, ITransactionalRequest
{
    /// <summary>Gets the inspection.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the title of the non-conformity of a failure, translated by the caller.</summary>
    public required string FailureTitle { get; init; }

    /// <summary>Gets the measurements.</summary>
    public Optional<IReadOnlyList<MeasurementLine>?> Measurements { get; init; }

    /// <summary>Gets a value indicating whether the inspection is closed.</summary>
    public Optional<bool?> Complete { get; init; }
}
