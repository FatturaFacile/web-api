// <copyright file="AttPunchRecorded.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Attendance;

/// <summary>A punch that was stored, or the earlier one that a repeat matched.</summary>
/// <param name="Event">The clock event.</param>
/// <param name="Detail">The attendance detail of the event.</param>
/// <param name="Duplicate">Whether the punch repeated one that was already recorded.</param>
public sealed record AttPunchRecorded(ClockEvent Event, AttClockDetail Detail, bool Duplicate);
