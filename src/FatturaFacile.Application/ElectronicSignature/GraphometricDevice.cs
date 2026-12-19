// <copyright file="GraphometricDevice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The device a graphometric capture was made on.</summary>
/// <param name="Name">The name of the device.</param>
/// <param name="PressureSupported">Whether the device senses the pressure of the pen.</param>
public sealed record GraphometricDevice(string? Name, bool? PressureSupported);
