// <copyright file="ListGrIrClosingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Lists the GR/IR closings of the tenant, the newest period first.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListGrIrClosingsQuery(GridRequest Grid) : IQuery<GridResult<GrIrClosingRunDto>>;
