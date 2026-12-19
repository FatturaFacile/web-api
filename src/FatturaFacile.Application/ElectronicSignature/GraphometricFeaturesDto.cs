// <copyright file="GraphometricFeaturesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The measures of a capture that characterise the writing.</summary>
public sealed class GraphometricFeaturesDto
{
    /// <summary>Gets the points captured.</summary>
    public int Points { get; init; }

    /// <summary>Gets the strokes.</summary>
    public int Strokes { get; init; }

    /// <summary>Gets the duration in milliseconds.</summary>
    public int DurationMs { get; init; }

    /// <summary>Gets the length of the path.</summary>
    public double PathLength { get; init; }

    /// <summary>Gets the average speed.</summary>
    public double AverageSpeed { get; init; }

    /// <summary>Gets the peak speed.</summary>
    public double PeakSpeed { get; init; }

    /// <summary>Gets the average acceleration.</summary>
    public double AverageAcceleration { get; init; }

    /// <summary>Gets the average pressure.</summary>
    public double AveragePressure { get; init; }

    /// <summary>Gets the peak pressure.</summary>
    public double PeakPressure { get; init; }

    /// <summary>Gets the average tilt of the pen.</summary>
    public double AverageTilt { get; init; }
}
