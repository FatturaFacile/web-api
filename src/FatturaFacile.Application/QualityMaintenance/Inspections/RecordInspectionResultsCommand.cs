// <copyright file="RecordInspectionResultsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Records results; sending the same values again leaves the same state.</summary>
public sealed record RecordInspectionResultsCommand : ICommand<InspectionDto>, ITransactionalRequest
{
    /// <summary>Gets the inspection.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the instrument of the inspection.</summary>
    public Optional<Guid?> InstrumentId { get; init; }

    /// <summary>Gets the results.</summary>
    public Optional<IReadOnlyList<InspectionResultInput>?> Results { get; init; }
}
