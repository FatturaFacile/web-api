// <copyright file="PrintInspection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The outcome of the inspection of a draft template.</summary>
/// <param name="Errors">The blocking violations.</param>
/// <param name="Warnings">The warnings.</param>
/// <param name="Compliance">The compliance badges.</param>
public sealed record PrintInspection(IReadOnlyList<PrintLayoutViolation> Errors, IReadOnlyList<PrintLayoutViolation> Warnings, PrintComplianceBadges Compliance)
{
    /// <summary>Gets a value indicating whether the draft breaks no blocking rule.</summary>
    public bool Valid => Errors.Count == 0;
}
