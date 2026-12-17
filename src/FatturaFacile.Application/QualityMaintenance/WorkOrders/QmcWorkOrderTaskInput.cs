// <copyright file="QmcWorkOrderTaskInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>A checklist step sent with a new work order.</summary>
public sealed record QmcWorkOrderTaskInput
{
    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets a value indicating whether the step is mandatory (default true).</summary>
    public bool? IsRequired { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
