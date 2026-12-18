// <copyright file="AttPeriodRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The limits of the periods the attendance routes accept.</summary>
public static class AttPeriodRules
{
    /// <summary>Gets the first year accepted.</summary>
    public static int MinYear => 2000;

    /// <summary>Gets the last year accepted.</summary>
    public static int MaxYear => 2100;
}
