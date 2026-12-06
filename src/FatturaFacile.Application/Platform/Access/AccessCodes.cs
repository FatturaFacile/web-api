// <copyright file="AccessCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Stable codes of the tenancy and access problems; each also names the translation key "problems.&lt;code&gt;".
/// </summary>
public static class AccessCodes
{
    /// <summary>
    /// The account is disabled (403).
    /// </summary>
    public const string AccountDisabled = "account_disabled";

    /// <summary>
    /// The tenant or user request context is missing (400).
    /// </summary>
    public const string MissingRequestContext = "missing_request_context";

    /// <summary>
    /// The declared user is not the authenticated user (403).
    /// </summary>
    public const string UserMismatch = "user_mismatch";

    /// <summary>
    /// No tenant was requested and the user belongs to none (400).
    /// </summary>
    public const string MissingTenantContext = "missing_tenant_context";

    /// <summary>
    /// The requested tenant does not exist (404).
    /// </summary>
    public const string TenantNotFound = "tenant_not_found";

    /// <summary>
    /// The user is not an active member of the tenant (403).
    /// </summary>
    public const string TenantAccessDenied = "tenant_access_denied";

    /// <summary>
    /// The tenant is suspended or archived (403).
    /// </summary>
    public const string TenantSuspended = "tenant_suspended";

    /// <summary>
    /// The tenant is in maintenance and the request writes (503).
    /// </summary>
    public const string TenantMaintenance = "tenant_maintenance";

    /// <summary>
    /// A read-only role sent an unsafe request (403).
    /// </summary>
    public const string ReadOnlyAccess = "read_only_access";

    /// <summary>
    /// The "X-Company-Id" header is not a valid identifier (400).
    /// </summary>
    public const string InvalidCompanyId = "invalid_company_id";

    /// <summary>
    /// The member is limited to other companies (403).
    /// </summary>
    public const string CompanyAccessRevoked = "company_access_revoked";

    /// <summary>
    /// The active branch does not exist or is inactive (404).
    /// </summary>
    public const string ActiveBranchNotFound = "active_branch_not_found";

    /// <summary>
    /// The active branch is not accessible to the user (403).
    /// </summary>
    public const string ActiveBranchForbidden = "active_branch_forbidden";

    /// <summary>
    /// The role or permissions do not open the module (403).
    /// </summary>
    public const string ModuleAccessDenied = "module_access_denied";

    /// <summary>
    /// The caller is not a platform administrator (403).
    /// </summary>
    public const string PlatformAdminRequired = "platform_admin_required";
}
