// <copyright file="SupplierPortalErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The errors of the supplier portal.</summary>
public static class SupplierPortalErrors
{
    /// <summary>A record is missing.</summary>
    /// <param name="what">The record kind.</param>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException Missing(string what) =>
        new("supplier_portal.errors." + what + "_not_found", "The requested record was not found.", parameters: null);

    /// <summary>A field is invalid.</summary>
    /// <param name="code">The error code.</param>
    /// <param name="field">The field.</param>
    /// <param name="message">The fallback message.</param>
    /// <returns>The exception.</returns>
    public static RequestValidationException Invalid(string code, string field, string message) =>
        RequestValidationException.ForKey("supplier_portal.errors." + code, field, message);

    /// <summary>The session belongs to no portal user.</summary>
    /// <returns>The exception.</returns>
    public static ForbiddenAccessException PortalUserRequired() =>
        new("supplier_portal.errors.portal_user_required", "Sign in with a personal portal account.");

    /// <summary>Only owners and administrators manage the users of the supplier.</summary>
    /// <returns>The exception.</returns>
    public static ForbiddenAccessException UserAdminRequired() =>
        new("supplier_portal.errors.portal_user_admin_required", "Only owners and administrators manage the users.");

    /// <summary>Only an owner manages owners.</summary>
    /// <returns>The exception.</returns>
    public static ForbiddenAccessException OnlyOwnerManagesOwners() =>
        new("supplier_portal.errors.only_owner_manages_owners", "Only an owner manages owners.");

    /// <summary>There is no valid supplier session.</summary>
    /// <returns>The exception.</returns>
    public static UnauthenticatedException SessionRequired() =>
        new("supplier_portal.errors.session_required", "A supplier portal session is required.");
}
