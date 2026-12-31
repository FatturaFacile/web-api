// <copyright file="GetGovAuditPlanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Gets an audit plan with its audits.</summary>
/// <param name="Id">The record.</param>
public sealed record GetGovAuditPlanQuery(Guid Id) : IRequest<GovAuditPlanDto>;
