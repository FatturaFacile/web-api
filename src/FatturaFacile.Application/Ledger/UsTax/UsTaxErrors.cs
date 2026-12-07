// <copyright file="UsTaxErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// The refusals of the US sales tax data, with the codes the translations use.
/// </summary>
public static class UsTaxErrors
{
    /// <summary>
    /// The code of a jurisdiction that does not exist.
    /// </summary>
    public const string JurisdictionNotFound = "ledger_us_tax_jurisdiction_not_found";

    /// <summary>
    /// The code of a rate that does not exist.
    /// </summary>
    public const string RateNotFound = "ledger_us_tax_rate_not_found";

    /// <summary>
    /// The code of a nexus that does not exist.
    /// </summary>
    public const string NexusNotFound = "ledger_us_tax_nexus_not_found";

    /// <summary>
    /// The code of an exemption certificate that does not exist.
    /// </summary>
    public const string CertificateNotFound = "ledger_us_tax_exemption_certificate_not_found";

    /// <summary>
    /// Creates the refusal of a jurisdiction that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException JurisdictionMissing() =>
        new(JurisdictionNotFound, "The US tax jurisdiction does not exist.", parameters: null);

    /// <summary>
    /// Creates the refusal of a rate that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException RateMissing() =>
        new(RateNotFound, "The US tax rate does not exist.", parameters: null);

    /// <summary>
    /// Creates the refusal of a nexus that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException NexusMissing() =>
        new(NexusNotFound, "The US tax nexus does not exist.", parameters: null);

    /// <summary>
    /// Creates the refusal of an exemption certificate that does not exist.
    /// </summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException CertificateMissing() =>
        new(CertificateNotFound, "The US tax exemption certificate does not exist.", parameters: null);

    /// <summary>
    /// Creates a validation refusal on a field.
    /// </summary>
    /// <param name="field">The field of the request.</param>
    /// <param name="message">The reason.</param>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException Refuse(string field, string message) => RequestValidationException.ForField(field, message);

    /// <summary>
    /// Creates the refusal of a period that ends before it starts.
    /// </summary>
    /// <param name="endField">The field of the end day.</param>
    /// <param name="startField">The field of the start day.</param>
    /// <returns>The exception (422).</returns>
    public static RequestValidationException EndBeforeStart(string endField, string startField)
    {
        ArgumentNullException.ThrowIfNull(endField);
        ArgumentNullException.ThrowIfNull(startField);
        return Refuse(endField, $"The {endField.Replace('_', ' ')} field must be a date after or equal to {startField.Replace('_', ' ')}.");
    }
}
