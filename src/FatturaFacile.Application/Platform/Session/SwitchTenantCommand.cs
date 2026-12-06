// <copyright file="SwitchTenantCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Session;

/// <summary>
/// Switches the active tenant of the caller (Laravel "POST /api/v1/auth/switch-tenant"); a <see langword="null"/>
/// tenant clears the selection. The choice is remembered and used when a request names no tenant.
/// </summary>
/// <param name="TenantId">The tenant to switch to, or <see langword="null"/> to clear the selection.</param>
public sealed record SwitchTenantCommand(Guid? TenantId) : ICommand<SwitchTenantResult?>, ITransactionalRequest;
