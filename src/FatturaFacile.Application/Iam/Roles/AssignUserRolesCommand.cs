// <copyright file="AssignUserRolesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Replaces the roles of a member.</summary>
/// <param name="UserId">The member.</param>
/// <param name="Input">The body.</param>
public sealed record AssignUserRolesCommand(Guid UserId, AssignRolesInput Input) : IRequest<bool>;
