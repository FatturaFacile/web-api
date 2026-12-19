// <copyright file="RosterIssueSeverities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The severities of a finding of the roster compliance rules.</summary>
public static class RosterIssueSeverities
{
    /// <summary>The assignment cannot be saved: a statutory rule, a leave, a missing mandatory certificate or a clash.</summary>
    public const string BlockingError = "blocking_error";

    /// <summary>The assignment is saved and shown with a badge: the planner decides.</summary>
    public const string Warning = "warning";
}
