// <copyright file="GetGovActionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>One remediation action.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetGovActionQuery(Guid Id)
    : IRequest<GovActionDto>;
