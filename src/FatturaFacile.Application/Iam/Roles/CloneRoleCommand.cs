// <copyright file="CloneRoleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Copies a role, its permissions, rules and field policies into a new custom role.</summary>
/// <param name="Id">The source role.</param>
/// <param name="Name">The name of the copy.</param>
public sealed record CloneRoleCommand(Guid Id, string Name) : IRequest<RoleDto>;
