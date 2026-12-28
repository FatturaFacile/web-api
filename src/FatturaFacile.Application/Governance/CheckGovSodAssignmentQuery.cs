// <copyright file="CheckGovSodAssignmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Tests a role with permissions against the active rules without saving anything.</summary>
/// <param name="Input">The assignment.</param>
/// <param name="UserId">The member whose exceptions count, if any.</param>
public sealed record CheckGovSodAssignmentQuery(GovSodCheckInput Input, string? UserId)
    : IRequest<GovSodCheckResultDto>;
