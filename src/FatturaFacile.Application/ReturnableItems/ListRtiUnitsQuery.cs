// <copyright file="ListRtiUnitsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the serialized units.</summary>
/// <param name="Status">The status.</param>
/// <param name="ContainerTypeId">The container type identifier.</param>
/// <param name="HolderType">The holder type.</param>
/// <param name="HolderId">The holder identifier.</param>
/// <param name="WarehouseId">The warehouse identifier.</param>
/// <param name="Search">The search.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListRtiUnitsQuery(string? Status, Guid? ContainerTypeId, string? HolderType, Guid? HolderId, Guid? WarehouseId, string? Search, int Page, int PerPage) : IQuery<GridPagedResult<RtiUnitDto>>;
