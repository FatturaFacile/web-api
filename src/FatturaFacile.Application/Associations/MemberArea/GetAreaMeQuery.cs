// <copyright file="GetAreaMeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Retrieves the authenticated member-area caller's profile, roles, and minor wards.
/// </summary>
/// <param name="AreaToken">The X-Area-Token header value.</param>
public sealed record GetAreaMeQuery(string? AreaToken) : IRequest<AreaMeDto>;
