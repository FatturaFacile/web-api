// <copyright file="GetOrgChartQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Builds the organisation chart of the active departments.</summary>
public sealed record GetOrgChartQuery : IRequest<IReadOnlyList<OrgChartNodeDto>>;
