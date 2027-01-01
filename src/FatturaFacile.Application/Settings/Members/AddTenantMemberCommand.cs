// <copyright file="AddTenantMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Gives an already registered account access to the current company.
/// </summary>
/// <param name="Email">The address of the account.</param>
/// <param name="Role">The role, "member" when omitted.</param>
/// <param name="CustomRoleId">Must be empty: custom roles are assigned in the role settings.</param>
/// <param name="Modules">The level of each module to configure.</param>
public sealed record AddTenantMemberCommand(string? Email, string? Role, IReadOnlyDictionary<string, string?>? Modules, string? CustomRoleId = null) : IRequest<Guid>;
