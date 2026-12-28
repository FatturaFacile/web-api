// <copyright file="PosXReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The totals of a shift at this moment, without closing it.</summary>
public sealed record PosXReportDto : PosFiguresDto
{
    /// <summary>Gets when the report was made.</summary>
    public DateTime GeneratedAt { get; init; }

    /// <summary>Gets the shift.</summary>
    public required PosSessionSummaryDto Session { get; init; }
}
