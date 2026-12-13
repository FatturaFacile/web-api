// <copyright file="ScanDriverReferenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The defaults of a scanner driver.
/// </summary>
/// <param name="Driver">The driver.</param>
/// <param name="IsRfid">Whether it reads tags.</param>
/// <param name="Defaults">The default configuration.</param>
public sealed record ScanDriverReferenceDto(string Driver, bool IsRfid, JsonObject Defaults);
