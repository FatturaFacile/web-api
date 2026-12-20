// <copyright file="ArubaConnectionTestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The outcome of the test of the connection to Aruba.</summary>
/// <param name="Ok">Whether Aruba accepted the credentials.</param>
/// <param name="Error">Why Aruba refused them.</param>
/// <param name="Configuration">The configuration after the test.</param>
public sealed record ArubaConnectionTestDto(bool Ok, string? Error, ArubaConfigurationDto Configuration);
