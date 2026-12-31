// <copyright file="GetGovAuditQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>One internal audit.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetGovAuditQuery(Guid Id)
    : IRequest<GovAuditDto>;
