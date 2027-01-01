// <copyright file="ListRtiUnitsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Lists the serialized units.</summary>
public sealed record ListRtiUnitsQuery(string? Status, Guid? ContainerTypeId, string? HolderType, Guid? HolderId, Guid? WarehouseId, string? Search, int Page, int PerPage) : IQuery<GridPagedResult<RtiUnitDto>>;
