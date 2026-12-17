// <copyright file="SpcLimitSetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>The center line and the control limits of a chart.</summary>
public sealed record SpcLimitSetDto
{
    /// <summary>Gets the center line.</summary>
    public decimal Center { get; init; }

    /// <summary>Gets the upper control limit.</summary>
    public decimal Ucl { get; init; }

    /// <summary>Gets the lower control limit.</summary>
    public decimal Lcl { get; init; }
}
