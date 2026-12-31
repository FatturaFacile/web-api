// <copyright file="CustomsDossierDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>One part of a split delivery.</summary>
public sealed record CustomsDossierDeliveryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the dossier.</summary>
    public Guid DossierId { get; init; }

    /// <summary>Gets the delivery note.</summary>
    public Guid? DeliveryNoteId { get; init; }

    /// <summary>Gets the packages.</summary>
    public int Packages { get; init; }

    /// <summary>Gets the gross weight in kilograms.</summary>
    public decimal GrossWeightKg { get; init; }

    /// <summary>Gets the day of the delivery.</summary>
    public DateOnly? DeliveredOn { get; init; }

    /// <summary>Gets who received the goods.</summary>
    public string? Recipient { get; init; }
}
