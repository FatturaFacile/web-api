// <copyright file="ListRolesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The roles of the company and the built-in ones.</summary>
public sealed record ListRolesQuery : IRequest<IReadOnlyList<RoleDto>>;
