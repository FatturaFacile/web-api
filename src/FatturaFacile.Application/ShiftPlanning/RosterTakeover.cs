// <copyright file="RosterTakeover.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A shift of a swap in the hands of the employee who would take it, with the outcome of the rules.</summary>
/// <param name="Shift">The shift.</param>
/// <param name="Period">The roster of the shift.</param>
/// <param name="TakerId">The employee who would take it.</param>
/// <param name="Report">The outcome of the rules.</param>
public sealed record RosterTakeover(RosterShiftAssignment Shift, RosterSchedulePeriod Period, Guid TakerId, RosterComplianceReport Report);
