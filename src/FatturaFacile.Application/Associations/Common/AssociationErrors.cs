// <copyright file="AssociationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Exception factories for the Associations module.
/// </summary>
public static class AssociationErrors
{
    /// <summary>Creates a 401 exception when the reader device credentials are missing or invalid.</summary>
    /// <returns>The exception.</returns>
    public static UnauthenticatedException DeviceUnauthorized() =>
        new("associations.device_unauthorized", "Unknown device or wrong secret.");

    /// <summary>Creates a 401 exception when the X-Area-Token header is missing or invalid.</summary>
    /// <returns>The exception.</returns>
    public static UnauthenticatedException AreaTokenRequired() =>
        new("associations.area_token_required", "The X-Area-Token header is required.");

    /// <summary>Creates a 403 exception when the role does not give the capability the records need.</summary>
    /// <returns>The exception.</returns>
    public static ForbiddenAccessException CapabilityForbidden() =>
        new("associations.capability_forbidden", "Your role does not give access to these records.");

    /// <summary>Creates a 404 exception when an association resource is not found or outside the caller's scope.</summary>
    /// <param name="message">The error message.</param>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotFound(string message = "Resource not found.") =>
        new("associations.not_found", message, parameters: null);

    /// <summary>Creates a 409 exception for state conflicts or duplicate votes.</summary>
    /// <param name="code">The machine-readable error code.</param>
    /// <param name="message">The error message.</param>
    /// <returns>The exception.</returns>
    public static ConflictException Conflict(string code, string message) =>
        new(code, message);

    /// <summary>Creates a 422 business rule violation exception.</summary>
    /// <param name="code">The machine-readable error code.</param>
    /// <param name="message">The error message.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException RuleViolation(string code, string message) =>
        new(code, message);

    /// <summary>Creates a 503 exception when the tenant is in maintenance mode and receives a write.</summary>
    /// <returns>The exception.</returns>
    public static ServiceUnavailableException MaintenanceMode() =>
        new("backup.maintenance", "The tenant is temporarily in maintenance mode.");
}
