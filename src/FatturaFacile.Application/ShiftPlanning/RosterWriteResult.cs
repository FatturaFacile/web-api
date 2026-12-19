// <copyright file="RosterWriteResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The outcome of writing a shift.</summary>
/// <param name="Assignment">The stored shift.</param>
/// <param name="Report">The compliance report; null for an open shift.</param>
/// <param name="PreviousEmployeeId">The employee the shift had before, if any.</param>
public sealed record RosterWriteResult(RosterShiftAssignment Assignment, RosterComplianceReport? Report, Guid? PreviousEmployeeId);
