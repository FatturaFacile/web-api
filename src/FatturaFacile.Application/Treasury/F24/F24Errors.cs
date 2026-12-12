// <copyright file="F24Errors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>The business errors of the F24 delegations.</summary>
public static class F24Errors
{
    /// <summary>The code of the missing delegation.</summary>
    public const string NotFoundCode = "treasury_f24_not_found";

    /// <summary>The code of a change of a delegation that is not a draft any more.</summary>
    public const string NotEditableCode = "treasury_f24_not_editable";

    /// <summary>The code of an operation that needs the telematic file.</summary>
    public const string NotGeneratedCode = "treasury_f24_not_generated";

    /// <summary>The delegation does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException NotFound() => new(NotFoundCode, "The F24 delegation does not exist.", parameters: null);

    /// <summary>A generated or paid delegation cannot be changed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotEditable() => new(NotEditableCode, "status", "A generated or paid F24 cannot be changed.");

    /// <summary>The telematic file has not been generated.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotGenerated() => new(NotGeneratedCode, "status", "The F24 file has not been generated yet.");
}
