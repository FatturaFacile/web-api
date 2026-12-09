// <copyright file="PpeFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// The fields of an item as received; a field that is not sent keeps its value.
/// </summary>
public abstract record PpeFields
{
    /// <summary>Gets the category.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the size.</summary>
    public Optional<string?> Size { get; init; }

    /// <summary>Gets the smallest height.</summary>
    public Optional<int?> MinHeightCm { get; init; }

    /// <summary>Gets the largest height.</summary>
    public Optional<int?> MaxHeightCm { get; init; }

    /// <summary>Gets the smallest weight.</summary>
    public Optional<int?> MinWeightKg { get; init; }

    /// <summary>Gets the largest weight.</summary>
    public Optional<int?> MaxWeightKg { get; init; }

    /// <summary>Gets the brand.</summary>
    public Optional<string?> Brand { get; init; }

    /// <summary>Gets the model.</summary>
    public Optional<string?> Model { get; init; }

    /// <summary>Gets the batch number.</summary>
    public Optional<string?> BatchNumber { get; init; }

    /// <summary>Gets the purchase date.</summary>
    public Optional<DateOnly?> PurchaseDate { get; init; }

    /// <summary>Gets the first use date.</summary>
    public Optional<DateOnly?> FirstUseDate { get; init; }

    /// <summary>Gets the end of the lifespan.</summary>
    public Optional<DateOnly?> ManufacturerMaxLifespanDate { get; init; }

    /// <summary>Gets the rental cycles.</summary>
    public Optional<int?> RentalCycleCount { get; init; }

    /// <summary>Gets the hours of use.</summary>
    public Optional<decimal?> CumulativeUsageHours { get; init; }

    /// <summary>Gets the last inspection date.</summary>
    public Optional<DateOnly?> LastInspectionDate { get; init; }

    /// <summary>Gets the next inspection date.</summary>
    public Optional<DateOnly?> NextInspectionDueDate { get; init; }

    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
