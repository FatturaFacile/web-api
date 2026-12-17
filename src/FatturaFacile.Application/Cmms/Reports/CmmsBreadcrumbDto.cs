// <copyright file="CmmsBreadcrumbDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>One step of the path to an asset.</summary>
/// <param name="Id">The asset.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="AssetLevel">The hierarchy level.</param>
public sealed record CmmsBreadcrumbDto(Guid Id, string Code, string Name, string AssetLevel);
