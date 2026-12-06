// <copyright file="GrIrClosingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// The errors of the GR/IR closings.
/// </summary>
public static class GrIrClosingErrors
{
    /// <summary>
    /// The code of the error of a closing that does not exist.
    /// </summary>
    public const string ClosingNotFound = "grir_closing_not_found";

    /// <summary>
    /// Builds the error of a closing that does not exist (or belongs to another tenant).
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException ClosingMissing() =>
        new(ClosingNotFound, "The GR/IR closing does not exist.", parameters: null);
}
