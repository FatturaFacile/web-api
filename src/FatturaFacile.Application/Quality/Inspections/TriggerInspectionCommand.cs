// <copyright file="TriggerInspectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Opens the inspections of the applicable plans, or of one plan.</summary>
public sealed record TriggerInspectionCommand : ICommand<IReadOnlyList<InspectionDto>>, ITransactionalRequest
{
    /// <summary>Gets the trigger stage.</summary>
    public Optional<string?> TriggerStage { get; init; }

    /// <summary>Gets the control plan.</summary>
    public Optional<Guid?> ControlPlanId { get; init; }

    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the lot quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the source kind.</summary>
    public Optional<string?> SourceType { get; init; }

    /// <summary>Gets the source.</summary>
    public Optional<Guid?> SourceId { get; init; }

    /// <summary>Gets the source number.</summary>
    public Optional<string?> SourceReference { get; init; }

    /// <summary>Gets the lot.</summary>
    public Optional<Guid?> LotId { get; init; }

    /// <summary>Gets the lot code.</summary>
    public Optional<string?> LotCode { get; init; }

    /// <summary>Gets the serial number.</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the inspector.</summary>
    public Optional<Guid?> InspectorId { get; init; }
}
