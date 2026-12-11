// <copyright file="ListWarrantyClaimsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Lists the warranty claims, the newest first ("GET /api/v1/returns/claims").
/// </summary>
/// <param name="Grid">The grid request (paging, sorting, column filters).</param>
/// <param name="Status">Only the claims in this status.</param>
/// <param name="WarrantyId">Only the claims on this warranty.</param>
/// <param name="RmaId">Only the claims linked to this return authorisation.</param>
public sealed record ListWarrantyClaimsQuery(GridRequest Grid, string? Status, string? WarrantyId, string? RmaId) : IQuery<GridResult<WarrantyClaimDto>>;
