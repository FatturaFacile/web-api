// <copyright file="SwitchTenantResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Session;

/// <summary>
/// The tenant the caller switched to.
/// </summary>
/// <param name="TenantId">The tenant identifier.</param>
/// <param name="Name">The tenant name.</param>
/// <param name="Country">The tenant country.</param>
/// <param name="Role">The role of the caller in the tenant.</param>
public sealed record SwitchTenantResult(Guid TenantId, string Name, string Country, string Role);
