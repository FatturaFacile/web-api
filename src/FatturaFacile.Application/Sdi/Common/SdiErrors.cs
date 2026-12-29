// <copyright file="SdiErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Sdi.Common;

/// <summary>
/// The business errors of the SDI endpoints.
/// </summary>
public static class SdiErrors
{
    /// <summary>The code of a file that cannot be generated again.</summary>
    public const string AlreadySentCode = "sdi_already_sent";

    /// <summary>The code of a resubmission that is not allowed.</summary>
    public const string ResubmissionCode = "resubmission_not_allowed";

    /// <summary>The code of a disabled simulator.</summary>
    public const string SandboxDisabledCode = "sandbox_disabled";

    /// <summary>The code of a transmission the channel refused.</summary>
    public const string ProviderCode = "sdi_provider_error";

    /// <summary>The field of the errors about the invoice.</summary>
    public const string InvoiceField = "invoice";

    /// <summary>Why an internal document is refused.</summary>
    public const string InternalDocument = "This is an internal document and is not sent to SDI.";

    /// <summary>
    /// The invoice already reached SDI.
    /// </summary>
    /// <param name="status">The SDI status.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException AlreadySent(string status) => new(
        AlreadySentCode,
        $"The invoice has already been transmitted to SDI (status: {status}).",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>
    /// The envelope cannot be resubmitted.
    /// </summary>
    /// <param name="message">The reason.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Resubmission(string message) => new(ResubmissionCode, message);

    /// <summary>
    /// An error about the invoice as a whole.
    /// </summary>
    /// <param name="messages">The messages.</param>
    /// <returns>The exception.</returns>
    public static RequestValidationException Invoice(IReadOnlyList<string> messages) =>
        new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [InvoiceField] = messages });
}
