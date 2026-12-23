// <copyright file="IntrastatErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Intrastat;

/// <summary>The business errors of INTRASTAT.</summary>
public static class IntrastatErrors
{
    /// <summary>The declaration does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DeclarationNotFound() =>
        new("intrastat_declaration_not_found", "The INTRASTAT declaration does not exist.", parameters: null);

    /// <summary>The line does not exist in the declaration.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException LineNotFound() =>
        new("intrastat_line_not_found", "The INTRASTAT declaration line does not exist.", parameters: null);

    /// <summary>The declaration was submitted and cannot be changed any more.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DeclarationLocked() =>
        new("intrastat_declaration_locked", "A submitted INTRASTAT declaration cannot be changed.");

    /// <summary>Another declaration of the company has the reference number.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException ReferenceNumberTaken() =>
        RequestValidationException.ForField("reference_number", "The reference number has already been taken.");

    /// <summary>The period does not exist in the periodicity of the declaration.</summary>
    /// <param name="periodicity">The periodicity.</param>
    /// <param name="max">The highest period.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException PeriodOutOfRange(string periodicity, int max) =>
        RequestValidationException.ForField("period", string.Create(CultureInfo.InvariantCulture, $"The period must be between 1 and {max} for the periodicity {periodicity}."));

    /// <summary>The declaration has to be validated before it is submitted.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DeclarationNotValidated() =>
        new("intrastat_declaration_not_validated", "Only a validated INTRASTAT declaration can be submitted or transmitted.");

    /// <summary>The transmission channel is not set up in this deployment.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ChannelUnavailable() =>
        new("intrastat_channel_unavailable", "The transmission channel is not available.");

    /// <summary>The product does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ProductNotFound() =>
        new("intrastat_product_not_found", "The product does not exist.", parameters: null);

    /// <summary>The product has no INTRASTAT profile.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ProductProfileNotFound() =>
        new("intrastat_product_profile_not_found", "The product has no INTRASTAT profile.", parameters: null);

    /// <summary>The submission date is in the future.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException SubmittedInTheFuture() =>
        RequestValidationException.ForField("submitted_at", "The submitted at field must be a date before or equal to now.");
}
