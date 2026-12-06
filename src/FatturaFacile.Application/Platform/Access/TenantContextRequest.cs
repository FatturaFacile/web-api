// <copyright file="TenantContextRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// The raw tenant, company and branch context declared by a request, before validation.
/// </summary>
public sealed record TenantContextRequest
{
    /// <summary>
    /// Gets the authenticated user.
    /// </summary>
    public required Guid UserId { get; init; }

    /// <summary>
    /// Gets a value indicating whether the account of the user is active.
    /// </summary>
    public bool UserIsActive { get; init; } = true;

    /// <summary>
    /// Gets the HTTP method (or "SEND" for in-process calls, treated as unsafe).
    /// </summary>
    public required string Method { get; init; }

    /// <summary>
    /// Gets the requested tenant ("X-Tenant-Id" header or "tenant_id" query), raw.
    /// </summary>
    public string? RequestedTenantId { get; init; }

    /// <summary>
    /// Gets the declared user ("X-User-Id" header or "user_id" query), raw.
    /// </summary>
    public string? DeclaredUserId { get; init; }

    /// <summary>
    /// Gets the requested company ("X-Company-Id" header), raw.
    /// </summary>
    public string? RequestedCompanyId { get; init; }

    /// <summary>
    /// Gets the requested branch ("X-Active-Branch-Id" header, "all" for the consolidated view), raw.
    /// </summary>
    public string? RequestedBranchId { get; init; }

    /// <summary>
    /// Gets a value indicating whether the target is a read-only safe route (a preview or simulation).
    /// </summary>
    public bool IsReadOnlySafeRoute { get; init; }
}
