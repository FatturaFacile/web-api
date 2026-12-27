// <copyright file="AssignRolesInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>The body of a role assignment.</summary>
/// <param name="RoleIds">The roles the member holds afterwards.</param>
/// <param name="CompanyId">The company the assignment is limited to.</param>
public sealed record AssignRolesInput(IReadOnlyList<Guid>? RoleIds, Guid? CompanyId);
