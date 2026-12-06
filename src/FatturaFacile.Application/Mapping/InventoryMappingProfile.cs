// <copyright file="InventoryMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// AutoMapper profile of the inventory features (the warehouse master data).
/// </summary>
public sealed class InventoryMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InventoryMappingProfile"/> class.
    /// </summary>
    public InventoryMappingProfile()
    {
        _ = CreateMap<Warehouse, WarehouseDto>();
    }
}
