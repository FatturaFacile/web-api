// <copyright file="ShiftErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The errors of the shift planning.</summary>
public static class ShiftErrors
{
    /// <summary>The shift type does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ShiftTypeNotFound() => new("hr_shift_type_not_found", "Shift type not found.", parameters: null);

    /// <summary>The shift does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ShiftNotFound() => new("hr_shift_not_found", "Shift not found.", parameters: null);

    /// <summary>Another shift type of the company already uses the code.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ShiftTypeCodeExists() =>
        new("hr_shift_type_code_exists", "code", "Another shift type already uses this code.");

    /// <summary>Another sequence of the company already uses the name.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException SequenceNameExists() =>
        new("hr_shift_sequence_name_exists", "name", "Another shift sequence already uses this name.");

    /// <summary>The employee already has a shift of this type on the day.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ShiftExists() =>
        new("hr_shift_exists", "shift_type_id", "The employee already has a shift of this type on that day.");

    /// <summary>The plan breaks the working time rules and the publication was not acknowledged.</summary>
    /// <param name="blocking">The blocking findings.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PublicationBlocked(int blocking) => new(
        "hr_shift_publication_blocked",
        "acknowledgement_reason",
        string.Create(CultureInfo.InvariantCulture, $"The plan has {blocking} findings against the working time rules: publish it with an acknowledgement reason to confirm."),
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = blocking.ToString(CultureInfo.InvariantCulture) });
}
