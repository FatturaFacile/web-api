// <copyright file="ListRtiSanitationQueueQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The units waiting for a wash or an inspection.</summary>
/// <param name="Status">The status.</param>
/// <param name="ContainerTypeId">The container type identifier.</param>
/// <param name="DueWithinDays">The due within days.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListRtiSanitationQueueQuery(string? Status, Guid? ContainerTypeId, int? DueWithinDays, int Page, int PerPage) : IQuery<GridPagedResult<RtiUnitDto>>;
