// <copyright file="ProfilePermissionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Roles;

/// <summary>What the signed-in member holds.</summary>
/// <param name="Permissions">The permissions.</param>
/// <param name="FieldPolicies">The field policies.</param>
/// <param name="CompanyId">The active company.</param>
/// <param name="Impersonation">The impersonation state.</param>
public sealed record ProfilePermissionsDto(IReadOnlyList<string> Permissions, IReadOnlyList<RoleFieldPolicyDto> FieldPolicies, Guid? CompanyId, ImpersonationStateDto Impersonation);
