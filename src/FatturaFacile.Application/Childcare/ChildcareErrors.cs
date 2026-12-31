// <copyright file="ChildcareErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Childcare;

/// <summary>Exception factories of the childcare module.</summary>
public static class ChildcareErrors
{
    /// <summary>Creates the 403 raised when the role does not give access to the area.</summary>
    /// <returns>The exception.</returns>
    public static ForbiddenAccessException CapabilityForbidden() =>
        new("childcare.capability_forbidden", "Your role does not give access to these records.");

    /// <summary>Creates the 404 of a record that does not exist in the company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotFound() =>
        new("childcare.not_found", "Resource not found.", parameters: null);

    /// <summary>Creates a 422 business rule violation.</summary>
    /// <param name="code">The error code.</param>
    /// <param name="message">The message.</param>
    /// <param name="parameters">The values substituted in the translated message.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException RuleViolation(string code, string message, IReadOnlyDictionary<string, object?>? parameters = null) =>
        new(code, message, parameters);

    /// <summary>Creates the 401 of a family request without token.</summary>
    /// <returns>The exception.</returns>
    public static UnauthenticatedException FamilyTokenRequired() =>
        new("childcare.family_token_required", "The X-Family-Token header is required.");

    /// <summary>Creates the 401 of an unknown, expired or revoked family token.</summary>
    /// <returns>The exception.</returns>
    public static UnauthenticatedException FamilyTokenInvalid() =>
        new("childcare.family_token_invalid", "The family token is not valid or has expired.");

    /// <summary>Creates the 422 of a reference to a record that does not exist.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception.</returns>
    public static RequestValidationException UnknownReference(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [$"The selected {field.Replace('_', ' ')} is invalid."] });
    }
}
