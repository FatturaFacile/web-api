// <copyright file="ListApprovalChainsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Lists the approval chains by leave type.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListApprovalChainsQuery(GridRequest Grid) : IRequest<GridResult<LmChainDto>>;
