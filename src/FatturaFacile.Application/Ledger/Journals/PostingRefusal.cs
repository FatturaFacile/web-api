// <copyright file="PostingRefusal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Turns the validation error of a refused posting into the plain reason the modules that keep a refusal (instead of failing the
/// request) store on their document.
/// </summary>
public static class PostingRefusal
{
    /// <summary>
    /// Reads the reason of a refused posting.
    /// </summary>
    /// <param name="error">The validation error raised by the ledger.</param>
    /// <returns>The messages of the error joined by a space, or the message of the exception when it carries none.</returns>
    public static string Reason(RequestValidationException error)
    {
        ArgumentNullException.ThrowIfNull(error);
        var messages = error.Errors.Values.SelectMany(static list => list).ToList();
        return messages.Count == 0 ? error.Message : string.Join(' ', messages);
    }
}
