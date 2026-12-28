// <copyright file="GetRoleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>One role.</summary>
/// <param name="Id">The role.</param>
/// <param name="Parts">The parts to include.</param>
public sealed record GetRoleQuery(Guid Id, RoleParts Parts) : IRequest<RoleDto>;
