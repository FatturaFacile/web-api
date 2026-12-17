// <copyright file="CompleteInspectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Completes an inspection; approvers may override the computed disposition.</summary>
public sealed record CompleteInspectionCommand : ICommand<InspectionDto>, ITransactionalRequest
{
    /// <summary>Gets the inspection.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets whether a rejection raises a non-conformity.</summary>
    public Optional<bool?> AutoNcr { get; init; }

    /// <summary>Gets the disposition replacing the computed one.</summary>
    public Optional<string?> OverrideStatus { get; init; }

    /// <summary>Gets the disposition notes.</summary>
    public Optional<string?> DispositionNotes { get; init; }

    /// <summary>Gets the inspected quantity.</summary>
    public Optional<decimal?> QuantityInspected { get; init; }

    /// <summary>Gets the rejected quantity.</summary>
    public Optional<decimal?> QuantityRejected { get; init; }
}
