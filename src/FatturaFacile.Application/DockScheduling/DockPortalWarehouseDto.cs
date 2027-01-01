// <copyright file="DockPortalWarehouseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The warehouse as the carrier sees it.</summary>
/// <param name="Name">The name.</param>
/// <param name="Address">The address.</param>
public sealed record DockPortalWarehouseDto(
    string? Name, string? Address);
