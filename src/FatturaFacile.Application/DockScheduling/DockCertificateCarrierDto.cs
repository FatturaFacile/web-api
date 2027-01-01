// <copyright file="DockCertificateCarrierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The carrier of a certificate.</summary>
/// <param name="Company">The company.</param>
/// <param name="TractorPlate">The tractor plate.</param>
/// <param name="TrailerPlate">The trailer plate.</param>
/// <param name="DriverName">The driver name.</param>
public sealed record DockCertificateCarrierDto(
    string? Company, string? TractorPlate, string? TrailerPlate, string? DriverName);
