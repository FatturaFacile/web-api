// <copyright file="OaiConnectionTestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The diagnostics and the settings they were recorded on.</summary>
/// <param name="Result">The outcome.</param>
/// <param name="Settings">The settings.</param>
public sealed record OaiConnectionTestDto(OaiConnectionResultDto Result, OaiSettingDto Settings);
