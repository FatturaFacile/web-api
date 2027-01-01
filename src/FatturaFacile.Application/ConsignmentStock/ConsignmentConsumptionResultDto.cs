// <copyright file="ConsignmentConsumptionResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The preview or the outcome of a consumption declaration.
/// </summary>
public sealed record ConsignmentConsumptionResultDto
{
    /// <summary>Gets the declaration; null for a preview.</summary>
    public Guid? DeclarationId { get; init; }

    /// <summary>Gets the declaration type.</summary>
    public required string DeclarationType { get; init; }

    /// <summary>Gets the lines.</summary>
    public required IReadOnlyList<ConsignmentConsumptionLineDto> Lines { get; init; }

    /// <summary>Gets the net total.</summary>
    public required decimal TotalNet { get; init; }

    /// <summary>Gets the gross total.</summary>
    public required decimal TotalGross { get; init; }

    /// <summary>Gets the kind of document.</summary>
    public string? GeneratedDocumentType { get; init; }

    /// <summary>Gets the document.</summary>
    public Guid? GeneratedDocumentId { get; init; }

    /// <summary>Gets the products now at or below the threshold.</summary>
    public required IReadOnlyList<ConsignmentReplenishmentDto> ReplenishmentAlerts { get; init; }
}
