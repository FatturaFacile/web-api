// <copyright file="ListTenantUsersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Settings.TenantUsers;

/// <summary>
/// Lists the members of the active tenant, suspended ones included, by name ("GET /api/v1/settings/users").
/// </summary>
public sealed record ListTenantUsersQuery : IQuery<IReadOnlyList<TenantMemberDto>>;
