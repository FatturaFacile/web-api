// <copyright file="TimeAndMaterialsPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>The lines a time and materials draft up to a date would carry.</summary>
public sealed record TimeAndMaterialsPreviewDto
{
    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<TimeAndMaterialsLineDto> Lines { get; init; } = [];

    /// <summary>Gets the hours billed.</summary>
    public decimal HoursTotal { get; init; }

    /// <summary>Gets the labour billed.</summary>
    public decimal LabourTotal { get; init; }

    /// <summary>Gets the costs recharged, before the markup.</summary>
    public decimal CostsTotal { get; init; }

    /// <summary>Gets the markup on the recharged costs.</summary>
    public decimal MarkupTotal { get; init; }

    /// <summary>Gets the total of the draft.</summary>
    public decimal BillableTotal { get; init; }

    /// <summary>Gets the amount lost to the cap.</summary>
    public decimal CappedOut { get; init; }

    /// <summary>Gets the hours the prepaid retainer covered (the retainer is not ported: always zero).</summary>
    public decimal RetainerCoveredHours { get; init; }
}
