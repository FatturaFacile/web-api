// <copyright file="ListMarginOverridesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.MarginOverrides;

/// <summary>
/// Lists the margin override approvals as a grid page, latest approval first ("GET /api/v1/pricing/margin-overrides").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="DocumentId">The document to keep, or <see langword="null"/>.</param>
public sealed record ListMarginOverridesQuery(GridRequest Grid, Guid? DocumentId) : IQuery<GridResult<MarginOverrideApprovalDto>>;
