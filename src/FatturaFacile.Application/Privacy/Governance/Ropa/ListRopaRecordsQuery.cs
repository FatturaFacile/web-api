// <copyright file="ListRopaRecordsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Lists the processing activities by code ("GET /api/v1/privacy/ropa").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="LegalBasis">Restricts the activities to a legal basis, when not blank.</param>
/// <param name="CrossBorder">Restricts the activities to those with ("true", "1") or without ("false", "0") transfers to other countries.</param>
/// <param name="IsActive">Restricts the activities to the active ("true", "1") or inactive ("false", "0") ones.</param>
public sealed record ListRopaRecordsQuery(GridRequest Grid, string? LegalBasis = null, string? CrossBorder = null, string? IsActive = null)
    : IQuery<GridResult<RopaRecordDto>>;
