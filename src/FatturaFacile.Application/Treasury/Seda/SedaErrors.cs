// <copyright file="SedaErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>The errors of the SEDA alignment.</summary>
public static class SedaErrors
{
    /// <summary>Unknown message.</summary>
    public const string MessageNotFoundCode = "treasury_sdd_seda_message_not_found";

    /// <summary>The request does not fit the mandate.</summary>
    public const string NotAllowedCode = "treasury_sdd_seda_not_allowed";

    /// <summary>The file is not an acceptance report.</summary>
    public const string FileInvalidCode = "treasury_sdd_seda_file_invalid";

    /// <summary>Unknown message.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException MessageNotFound() => new(MessageNotFoundCode, "The SEDA message does not exist.", parameters: null);

    /// <summary>The request does not fit the mandate.</summary>
    /// <param name="type">The requested type.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotAllowed(string type) => new(
        NotAllowedCode,
        "type",
        $"The {type} request is not allowed in the current state of the mandate.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = type });

    /// <summary>The file is not an acceptance report.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException FileInvalid() => new(FileInvalidCode, "file", "The SEDA file is not valid.");
}
