// <copyright file="RemoveUserTenantAccessCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Removes the access of a user to a company.
/// </summary>
/// <param name="UserId">The user.</param>
/// <param name="TenantId">The company.</param>
public sealed record RemoveUserTenantAccessCommand(Guid UserId, Guid TenantId) : ICommand<IReadOnlyList<UserTenantAccessDto>>, ITransactionalRequest;
