// <copyright file="TenancyOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Settings of the tenant resolution (configuration section "Tenancy"; Laravel "config/tenancy.php" and the
/// read-only keys of "config/permissions.php").
/// </summary>
public sealed class TenancyOptions
{
    /// <summary>
    /// The configuration section name.
    /// </summary>
    public const string SectionName = "Tenancy";

    /// <summary>
    /// Gets or sets a value indicating whether tenant-scoped requests must declare both the tenant
    /// ("X-Tenant-Id" or "tenant_id") and the user ("X-User-Id" or "user_id"). Laravel default: <see langword="true"/>.
    /// </summary>
    public bool RequireRequestContext { get; set; } = true;

    /// <summary>
    /// Gets or sets the roles limited to safe HTTP methods outside the read-only safe routes.
    /// </summary>
    public IList<string> ReadOnlyRoles { get; set; } = ["accountant_readonly"];

    /// <summary>
    /// Gets or sets the endpoint names a read-only role may call with unsafe methods (previews, simulations).
    /// </summary>
    public IList<string> ReadOnlySafeRoutes { get; set; } = [];

    /// <summary>
    /// Gets or sets the "Retry-After" seconds of a write refused because the tenant is in maintenance.
    /// </summary>
    public int MaintenanceRetryAfterSeconds { get; set; } = 60;
}
