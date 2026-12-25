// <copyright file="MeasureAggregation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>How the values of a measure are combined.</summary>
public enum MeasureAggregation
{
    /// <summary>The sum; empty without values.</summary>
    Sum = 0,

    /// <summary>The sum; zero without values.</summary>
    SumOrZero = 1,

    /// <summary>The average of the values.</summary>
    Average = 2,

    /// <summary>The number of rows.</summary>
    Count = 3,

    /// <summary>The number of different values.</summary>
    CountDistinct = 4,
}
