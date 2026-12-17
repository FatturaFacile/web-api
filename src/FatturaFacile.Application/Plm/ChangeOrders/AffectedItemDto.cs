// <copyright file="AffectedItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>An affected item.</summary>
public sealed record AffectedItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the item code.</summary>
    public string? ItemCode { get; init; }

    /// <summary>Gets the item name.</summary>
    public string? ItemName { get; init; }

    /// <summary>Gets the new revision.</summary>
    public string ToRevision { get; init; } = string.Empty;

    /// <summary>Gets the summary.</summary>
    public string? ChangeSummary { get; init; }

    /// <summary>Gets the disposition.</summary>
    public string? DispositionRule { get; init; }

    /// <summary>Gets the cutover mode.</summary>
    public string? CutoverMode { get; init; }

    /// <summary>Gets the effective date.</summary>
    public DateOnly? EffectiveDate { get; init; }

    /// <summary>Gets the cutover lot.</summary>
    public string? LotSerialCutover { get; init; }

    /// <summary>Gets the quarantined lots.</summary>
    public int QuarantinedLotsCount { get; init; }

    /// <summary>Gets the obsoleted drawings.</summary>
    public int MesDrawingsObsoletedCount { get; init; }
}
