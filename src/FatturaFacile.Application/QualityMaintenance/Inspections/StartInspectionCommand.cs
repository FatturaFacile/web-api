// <copyright file="StartInspectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Starts an inspection from an active plan.</summary>
public sealed record StartInspectionCommand : ICommand<InspectionDto>, ITransactionalRequest
{
    /// <summary>Gets the plan.</summary>
    public Optional<Guid?> PlanId { get; init; }

    /// <summary>Gets the lot number.</summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>Gets the serial number.</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the kind of referenced record.</summary>
    public Optional<string?> ReferenceType { get; init; }

    /// <summary>Gets the referenced record.</summary>
    public Optional<string?> ReferenceId { get; init; }

    /// <summary>Gets the label of the referenced record.</summary>
    public Optional<string?> ReferenceLabel { get; init; }

    /// <summary>Gets the inspector.</summary>
    public Optional<Guid?> InspectorId { get; init; }

    /// <summary>Gets the inspected quantity.</summary>
    public Optional<decimal?> QuantityInspected { get; init; }

    /// <summary>Gets whether a rejection raises a non-conformity.</summary>
    public Optional<bool?> AutoNcr { get; init; }
}
