// <copyright file="CustomsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Customs;

/// <summary>The business errors of customs.</summary>
public static class CustomsErrors
{
    /// <summary>The declaration does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DeclarationNotFound() =>
        new("customs_declaration_not_found", "The customs declaration does not exist.", parameters: null);

    /// <summary>The line to copy does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ItemNotFound() =>
        new("customs_item_not_found", "The customs declaration line does not exist.", parameters: null);

    /// <summary>The code does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException MasterRecordNotFound() =>
        new("customs_master_record_not_found", "The customs code does not exist.", parameters: null);

    /// <summary>The code table does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException MasterTypeNotFound() =>
        new("customs_master_type_not_found", "The customs code table does not exist.", parameters: null);

    /// <summary>A generic code is shared by every company.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException GenericRecordReadOnly() =>
        new("customs_master_record_generic", "A generic customs code is read-only.");

    /// <summary>The declaration is past the point where its content can change.</summary>
    /// <param name="status">The status of the declaration.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DeclarationLocked(string status) =>
        new(
            "customs_declaration_locked",
            $"A declaration in status {status} cannot be changed.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>A declaration sent to customs cannot be deleted.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DeclarationSubmitted() =>
        new("customs_declaration_submitted", "A declaration sent to customs cannot be deleted.");

    /// <summary>Transit has no e-dec message.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NoEdecMessageForTransit() =>
        new("customs_transit_without_edec", "e-dec carries import and export declarations only: transit has no e-dec message.");

    /// <summary>Only a validated declaration can be sent.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DeclarationNotValidated() =>
        new("customs_declaration_not_validated", "Only a validated declaration can be submitted.");

    /// <summary>A declaration at customs is annulled there.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DeclarationNotCancellable() =>
        new("customs_declaration_not_cancellable", "A submitted declaration is corrected or annulled at customs, not here.");

    /// <summary>The declaration is not in transit.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NoTransitDocument() =>
        new("customs_no_transit_document", "The declaration has no T1 or T2 transit document.");

    /// <summary>The e-dec channel cannot transmit.</summary>
    /// <returns>The exception to throw.</returns>
    public static UpstreamFailureException ChannelUnavailable() =>
        new("customs_channel_unavailable", "Live transmission to BAZG is not available on this installation.");

    /// <summary>A request names a record that does not exist.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidReference(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return RequestValidationException.ForField(field, "The selected " + field.Replace('_', ' ') + " is invalid.");
    }
}
