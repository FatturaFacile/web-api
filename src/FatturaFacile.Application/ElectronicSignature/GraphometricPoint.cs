// <copyright file="GraphometricPoint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>A sample of the pen on the tablet.</summary>
/// <param name="X">The horizontal position, from 0 to 10000.</param>
/// <param name="Y">The vertical position, from 0 to 10000.</param>
/// <param name="Pressure">The pressure, from 0 to 1.</param>
/// <param name="T">The time since the pen touched down, in milliseconds, from 0 to 600000.</param>
/// <param name="Stroke">The stroke the sample belongs to, from 0 to 500.</param>
/// <param name="TiltX">The tilt along x, from -90 to 90 degrees.</param>
/// <param name="TiltY">The tilt along y, from -90 to 90 degrees.</param>
public sealed record GraphometricPoint(double? X, double? Y, double? Pressure, double? T, int? Stroke, double? TiltX, double? TiltY);
