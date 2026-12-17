// <copyright file="RecordInspectionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Records an inspection.</summary>
public sealed record RecordInspectionCommand : ICommand<ProductionInspectionDto>, ITransactionalRequest
{
    /// <summary>Gets the plan.</summary>
    public Optional<Guid?> QualityPlanId { get; init; }

    /// <summary>Gets the point.</summary>
    public Optional<string?> InspectionPoint { get; init; }

    /// <summary>Gets the production order.</summary>
    public Optional<Guid?> ProductionOrderId { get; init; }

    /// <summary>Gets the operation.</summary>
    public Optional<Guid?> ProductionOrderOperationId { get; init; }

    /// <summary>Gets the receipt.</summary>
    public Optional<Guid?> MaterialMovementId { get; init; }

    /// <summary>Gets the sample size.</summary>
    public Optional<int?> SampleSize { get; init; }

    /// <summary>Gets the defects counted.</summary>
    public Optional<int?> DefectCount { get; init; }

    /// <summary>Gets the quantity inspected.</summary>
    public Optional<decimal?> QuantityInspected { get; init; }

    /// <summary>Gets the quantity rejected, the whole when it fails.</summary>
    public Optional<decimal?> QuantityRejected { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the measured values.</summary>
    public Optional<IReadOnlyList<InspectionResultInput>?> CharacteristicResults { get; init; }
}
