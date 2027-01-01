// <copyright file="DockWarehouseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A warehouse reference.</summary>
/// <param name="Id">The id.</param>
/// <param name="Name">The name.</param>
public sealed record DockWarehouseDto(
    Guid Id, string Name);
