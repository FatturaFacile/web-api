// <copyright file="RtiCompleteCycleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The outcome of a cycle.</summary>
/// <param name="Outcome">The outcome.</param>
/// <param name="CertificateNumber">The certificate number.</param>
/// <param name="PerformedBy">The performed by.</param>
/// <param name="CompletedAt">The completed at.</param>
/// <param name="NextInspectionValidUntil">The next inspection valid until.</param>
/// <param name="Notes">The notes.</param>
public sealed record RtiCompleteCycleInput(
    string? Outcome = null,
    string? CertificateNumber = null,
    string? PerformedBy = null,
    DateTime? CompletedAt = null,
    DateOnly? NextInspectionValidUntil = null,
    string? Notes = null);
