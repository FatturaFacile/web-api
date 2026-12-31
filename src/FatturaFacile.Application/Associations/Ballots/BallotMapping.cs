// <copyright file="BallotMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Maps ballots to their view.</summary>
public static class BallotMapping
{
    /// <summary>Reads the options of a ballot.</summary>
    /// <param name="ballot">The ballot.</param>
    /// <returns>The options.</returns>
    public static IReadOnlyList<string> Options(AssociationBallot ballot)
    {
        ArgumentNullException.ThrowIfNull(ballot);
        return JsonSerializer.Deserialize<List<string>>(ballot.OptionsJson) ?? [];
    }

    /// <summary>Builds the view of a ballot.</summary>
    /// <param name="ballot">The ballot.</param>
    /// <param name="voters">The people who voted.</param>
    /// <param name="liveResults">The running counts.</param>
    /// <returns>The view.</returns>
    public static BallotDto ToDto(AssociationBallot ballot, int voters, BallotTallyDto? liveResults)
    {
        ArgumentNullException.ThrowIfNull(ballot);
        return new BallotDto(
            ballot.Id,
            ballot.MeetingId,
            ballot.AgendaItemId,
            ballot.Question,
            Options(ballot),
            ballot.IsSecret,
            ballot.MajorityRule,
            ballot.QualifiedPercent,
            ballot.Status,
            ballot.OpenedAt,
            ballot.ClosedAt,
            ballot.ResultsJson is null ? null : JsonSerializer.Deserialize<BallotTallyDto>(ballot.ResultsJson),
            voters,
            liveResults);
    }
}
