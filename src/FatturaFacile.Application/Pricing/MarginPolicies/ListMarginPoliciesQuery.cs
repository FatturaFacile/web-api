// <copyright file="ListMarginPoliciesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Pricing.MarginPolicies;

/// <summary>
/// Lists the margin policies as a grid page, newest first ("GET /api/v1/pricing/margin-policies").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Scope">The scope to keep, or <see langword="null"/>.</param>
/// <param name="ScopeId">The scoped record to keep, or <see langword="null"/>.</param>
public sealed record ListMarginPoliciesQuery(GridRequest Grid, string? Scope, Guid? ScopeId) : IQuery<GridResult<MarginPolicyDto>>;
