// <copyright file="OverheadShareDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>The share of the overhead pool a project received.</summary>
public sealed record OverheadShareDto
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the share in percent.</summary>
    [FixedScaleDecimal(2)]
    public decimal SharePercent { get; init; }

    /// <summary>Gets the amount.</summary>
    [FixedScaleDecimal(4)]
    public decimal Amount { get; init; }
}
