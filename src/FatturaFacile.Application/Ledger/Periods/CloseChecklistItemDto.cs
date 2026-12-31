// <copyright file="CloseChecklistItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// One condition of a period or year close.
/// </summary>
/// <param name="Code">The code of the check.</param>
/// <param name="Label">The label, localized by the API.</param>
/// <param name="Blocking">Whether a failure blocks the close.</param>
/// <param name="Passed">Whether the check passed.</param>
/// <param name="Count">The number of offending items.</param>
public sealed record CloseChecklistItemDto(string Code, string Label, bool Blocking, bool Passed, int Count)
{
    /// <summary>
    /// The prefix of the translation keys of the checks.
    /// </summary>
    public const string KeyPrefix = "period.close.checklist.";

    /// <summary>
    /// Gets the translation key of the label.
    /// </summary>
    public string MessageKey => KeyPrefix + Code;
}
