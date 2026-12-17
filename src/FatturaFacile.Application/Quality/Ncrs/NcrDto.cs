// <copyright file="NcrDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>A non-conformity report of quality inspection.</summary>
public sealed record NcrDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the source type.</summary>
    public string SourceType { get; init; } = string.Empty;

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the status: open, dispositioned, closed or cancelled.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the disposition.</summary>
    public string Disposition { get; init; } = string.Empty;

    /// <summary>Gets the notes of the disposition.</summary>
    public string? DispositionNotes { get; init; }

    /// <summary>Gets the time of the disposition.</summary>
    public DateTime? DispositionedAt { get; init; }

    /// <summary>Gets the inspection.</summary>
    public Guid? InspectionId { get; init; }

    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the lot code.</summary>
    public string? LotCode { get; init; }

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the affected quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the unit.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets the bin the goods were found in.</summary>
    public Guid? OriginLocationId { get; init; }

    /// <summary>Gets the quarantine bin.</summary>
    public Guid? QuarantineLocationId { get; init; }

    /// <summary>Gets a value indicating whether the lot is held by this NCR.</summary>
    public bool IsQuarantined { get; init; }

    /// <summary>Gets a value indicating whether the goods are used as they are.</summary>
    public bool ConcessionGranted { get; init; }

    /// <summary>Gets the currency of the costs.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public decimal UnitCost { get; init; }

    /// <summary>Gets the cost of poor quality.</summary>
    public NcrCopqDto? Copq { get; init; }

    /// <summary>Gets the documents of the disposition.</summary>
    public NcrDocumentsDto? Documents { get; init; }

    /// <summary>Gets the day the non-conformity was detected.</summary>
    public DateOnly OpenedAt { get; init; }

    /// <summary>Gets the time of closure.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the 8D investigations of the NCR; only the detail lists them.</summary>
    public IReadOnlyList<NcrEightDDto>? EightD { get; init; }
}
