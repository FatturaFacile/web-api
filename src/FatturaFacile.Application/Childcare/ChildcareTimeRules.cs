// <copyright file="ChildcareTimeRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>Compares times of day written as HH:mm.</summary>
public static class ChildcareTimeRules
{
    /// <summary>Returns false only when both are times and the end does not follow the start.</summary>
    /// <param name="startsAt">The start.</param>
    /// <param name="endsAt">The end.</param>
    /// <returns>Whether the order is acceptable.</returns>
    public static bool EndsAfter(string? startsAt, string? endsAt) =>
        !ChildcareClock.TryParseTime(startsAt, out var start) || !ChildcareClock.TryParseTime(endsAt, out var end) || end > start;
}
