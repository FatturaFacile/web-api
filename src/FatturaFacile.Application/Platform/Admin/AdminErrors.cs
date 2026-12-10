// <copyright file="AdminErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// The problem codes of the platform administration (translated as "problems.&lt;code&gt;").
/// </summary>
public static class AdminErrors
{
    /// <summary>
    /// The user does not exist.
    /// </summary>
    public const string UserNotFound = "admin_user_not_found";

    /// <summary>
    /// The company does not exist.
    /// </summary>
    public const string TenantNotFound = "admin_tenant_not_found";

    /// <summary>
    /// The access request does not exist.
    /// </summary>
    public const string AccessRequestNotFound = "admin_access_request_not_found";

    /// <summary>
    /// A company needs at least one active owner.
    /// </summary>
    public const string LastOwner = "last_owner";

    /// <summary>
    /// The access request was already decided or the requester has not verified the e-mail address.
    /// </summary>
    public const string AccessRequestNotDecidable = "access_request_not_decidable";
}
