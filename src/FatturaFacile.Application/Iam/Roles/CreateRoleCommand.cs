// <copyright file="CreateRoleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Creates a custom role.</summary>
/// <param name="Input">The body.</param>
public sealed record CreateRoleCommand(RoleInput Input) : IRequest<RoleDto>;
