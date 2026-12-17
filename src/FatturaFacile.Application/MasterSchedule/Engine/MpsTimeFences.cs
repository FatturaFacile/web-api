// <copyright file="MpsTimeFences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;

namespace FatturaFacile.Application.MasterSchedule.Engine;

/// <summary>The frozen, slushy and liquid zones counted from the anchor date.</summary>
public static class MpsTimeFences
{
    /// <summary>Finds the zone of a bucket from its first day.</summary>
    /// <param name="anchor">The anchor date.</param>
    /// <param name="start">The first day of the bucket.</param>
    /// <param name="frozenDays">The days of the frozen zone.</param>
    /// <param name="slushyDays">The days of the slushy zone.</param>
    /// <returns>The zone.</returns>
    public static string Classify(DateOnly anchor, DateOnly start, int frozenDays, int slushyDays)
    {
        var offset = start.DayNumber - anchor.DayNumber;
        return offset switch
        {
            _ when offset < frozenDays => MpsVocabulary.Frozen,
            _ when offset < frozenDays + slushyDays => MpsVocabulary.Slushy,
            _ => MpsVocabulary.Liquid,
        };
    }

    /// <summary>Gets the last day covered by the three zones.</summary>
    /// <param name="anchor">The anchor date.</param>
    /// <param name="totalDays">The days of the three zones.</param>
    /// <returns>The last day.</returns>
    public static DateOnly WindowEnd(DateOnly anchor, int totalDays) => anchor.AddDays(Math.Max(1, totalDays) - 1);
}
