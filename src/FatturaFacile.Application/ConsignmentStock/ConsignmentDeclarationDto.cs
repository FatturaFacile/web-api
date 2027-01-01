// <copyright file="ConsignmentDeclarationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// A consumption declaration.
/// </summary>
public sealed record ConsignmentDeclarationDto
{
    /// <summary>Gets the identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the agreement.</summary>
    public required Guid AgreementId { get; init; }

    /// <summary>Gets the type.</summary>
    public required string DeclarationType { get; init; }

    /// <summary>Gets the period date.</summary>
    public required DateOnly PeriodDate { get; init; }

    /// <summary>Gets who reported.</summary>
    public Guid? ReportedByUserId { get; init; }

    /// <summary>Gets the consumed lines.</summary>
    public required JsonElement ConsumedLines { get; init; }

    /// <summary>Gets the kind of document.</summary>
    public string? GeneratedDocumentType { get; init; }

    /// <summary>Gets the document.</summary>
    public Guid? GeneratedDocumentId { get; init; }

    /// <summary>Gets the net total.</summary>
    public required decimal TotalNet { get; init; }

    /// <summary>Gets the gross total.</summary>
    public required decimal TotalGross { get; init; }

    /// <summary>Gets the status.</summary>
    public required string Status { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
