// <copyright file="UpdateTenantMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Changes the role and the module levels of a member of the current company.
/// </summary>
/// <param name="UserId">The member.</param>
/// <param name="Role">The new role, unchanged when omitted.</param>
/// <param name="Modules">The level of each module to change.</param>
/// <param name="CustomRoleId">Must be empty: custom roles are assigned in the role settings.</param>
public sealed record UpdateTenantMemberCommand(Guid UserId, string? Role, IReadOnlyDictionary<string, string?>? Modules, string? CustomRoleId = null) : IRequest<Guid>;
