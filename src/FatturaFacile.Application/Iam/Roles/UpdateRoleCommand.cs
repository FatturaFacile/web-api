// <copyright file="UpdateRoleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>Changes a custom role; no answer when the expected version is stale.</summary>
/// <param name="Id">The role.</param>
/// <param name="Input">The body.</param>
/// <param name="ExpectedVersion">The "If-Match" value.</param>
public sealed record UpdateRoleCommand(Guid Id, RoleInput Input, string? ExpectedVersion) : IRequest<RoleDto?>;
