// <copyright file="AttSwipeOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The outcome of a swipe with the message of its rejection.</summary>
/// <param name="Result">The outcome shown to the device.</param>
/// <param name="Message">The English message of the rejection, null for an accepted swipe.</param>
public sealed record AttSwipeOutcome(AttTerminalResultDto Result, string? Message);
