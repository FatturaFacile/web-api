// <copyright file="TenantStatus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Enums;

/// <summary>
/// Lifecycle status of a tenant (column "tenants.status"). Only active tenants can be entered.
/// </summary>
public enum TenantStatus
{
    /// <summary>
    /// The tenant is operational.
    /// </summary>
    Active = 0,

    /// <summary>
    /// The tenant is suspended: its members are refused with 403 "tenant_suspended".
    /// </summary>
    Suspended = 1,

    /// <summary>
    /// The tenant is closed and kept only for retention.
    /// </summary>
    Archived = 2,
}
