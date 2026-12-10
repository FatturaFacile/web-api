// <copyright file="ListUserTenantAccessQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Lists the companies a user can access.
/// </summary>
/// <param name="UserId">The user.</param>
public sealed record ListUserTenantAccessQuery(Guid UserId) : IQuery<IReadOnlyList<UserTenantAccessDto>>;
