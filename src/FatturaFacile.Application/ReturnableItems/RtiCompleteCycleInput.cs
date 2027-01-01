// <copyright file="RtiCompleteCycleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The outcome of a cycle.</summary>
public sealed record RtiCompleteCycleInput(
    string? Outcome = null,
    string? CertificateNumber = null,
    string? PerformedBy = null,
    DateTime? CompletedAt = null,
    DateOnly? NextInspectionValidUntil = null,
    string? Notes = null);
