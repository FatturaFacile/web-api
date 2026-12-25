// <copyright file="CorporateGroupErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>The refusals of the corporate group module.</summary>
public static class CorporateGroupErrors
{
    /// <summary>The company does not exist in the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException CompanyNotFound() => new("company_not_found", "Company not found.", parameters: null);

    /// <summary>The site does not belong to the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException SiteNotFound() => new("company_site_not_found", "Company site not found.", parameters: null);

    /// <summary>The user is not a member of the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException MemberNotFound() => new("company_member_not_found", "Company member not found.", parameters: null);

    /// <summary>The user holds no such permission on the company.</summary>
    /// <param name="permission">The missing permission.</param>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException PermissionDenied(string permission) => new(
        "company_permission_denied",
        "Missing permission: " + permission + ".",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["permission"] = permission });

    /// <summary>The action is reserved to the owner and the administrators of the tenant.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException AdministratorRequired() =>
        new("company_admin_required", "Only the owner and the administrators of the organization can do this.");
}
