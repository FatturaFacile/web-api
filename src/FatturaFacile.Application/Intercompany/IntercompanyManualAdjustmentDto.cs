// <copyright file="IntercompanyManualAdjustmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A manual consolidation adjustment.
/// </summary>
public sealed record IntercompanyManualAdjustmentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the consolidation run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the document reference.</summary>
    public string Reference { get; init; } = string.Empty;

    /// <summary>Gets the reason.</summary>
    public string Reason { get; init; } = string.Empty;

    /// <summary>Gets the status: active or void.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the total of the debits.</summary>
    public string Amount { get; init; } = string.Empty;

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<IntercompanyManualLineDto> Lines { get; init; } = [];

    /// <summary>Gets when it was added.</summary>
    public DateTime? CreatedAt { get; init; }
}
