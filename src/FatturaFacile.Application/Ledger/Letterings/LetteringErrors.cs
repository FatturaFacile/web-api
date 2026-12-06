// <copyright file="LetteringErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Letterings;

/// <summary>
/// The errors of the lettering of ledger lines (Laravel "validation.lettering_*").
/// </summary>
public static class LetteringErrors
{
    /// <summary>
    /// The code of a lettering that does not exist.
    /// </summary>
    public const string LetteringNotFound = "ledger_lettering_not_found";

    /// <summary>
    /// The field the lettering errors are reported under.
    /// </summary>
    public const string Field = "journal_line_ids";

    /// <summary>
    /// Builds the error of a lettering that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException Missing() =>
        new(LetteringNotFound, "The lettering does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of lines that do not exist or are fewer than two.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException LinesInvalid() =>
        RequestValidationException.ForField(Field, "Select at least two existing ledger lines.");

    /// <summary>
    /// Builds the error of lines of entries that are not posted.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException LinesNotPosted() =>
        RequestValidationException.ForField(Field, "Only lines of posted entries can be lettered.");

    /// <summary>
    /// Builds the error of lines of different accounts or partners.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException LinesMixed() =>
        RequestValidationException.ForField(Field, "The lines must belong to the same account and the same partner.");

    /// <summary>
    /// Builds the error of lines that are lettered already.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException LinesAlreadyLettered() =>
        RequestValidationException.ForField(Field, "One or more lines are already lettered.");

    /// <summary>
    /// Builds the error of lines whose debits and credits do not cancel out.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static RequestValidationException NotBalanced() =>
        RequestValidationException.ForField(Field, "The debits and credits of the selected lines do not cancel out.");
}
