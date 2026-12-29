// <copyright file="CamtErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>The refusals of the account statement viewer.</summary>
public static class CamtErrors
{
    /// <summary>The code of a document that is not well-formed XML or holds an unreadable amount.</summary>
    public const string UnreadableCode = "camt_unreadable";

    /// <summary>The code of a document that is not a camt.052, camt.053 or camt.054 message.</summary>
    public const string UnsupportedCode = "camt_unsupported";

    /// <summary>A document cannot be read.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException Unreadable() =>
        new(UnreadableCode, "The file is not a readable XML statement.");

    /// <summary>A document is another kind of message.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException Unsupported() =>
        new(UnsupportedCode, "The file is not a camt.052, camt.053 or camt.054 message.");

    /// <summary>The files are over a limit.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException TooLarge() =>
        new("camt_too_large", "The files are too large.");

    /// <summary>An archive cannot be opened.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException InvalidArchive() =>
        new("camt_zip_invalid", "The ZIP archive cannot be opened.");

    /// <summary>An archive holds no readable statement.</summary>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException EmptyArchive() =>
        new("camt_zip_empty", "The ZIP archive holds no readable statement.");
}
