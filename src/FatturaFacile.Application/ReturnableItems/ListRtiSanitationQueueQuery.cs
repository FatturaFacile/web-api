// <copyright file="ListRtiSanitationQueueQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The units waiting for a wash or an inspection.</summary>
public sealed record ListRtiSanitationQueueQuery(string? Status, Guid? ContainerTypeId, int? DueWithinDays, int Page, int PerPage) : IQuery<GridPagedResult<RtiUnitDto>>;
