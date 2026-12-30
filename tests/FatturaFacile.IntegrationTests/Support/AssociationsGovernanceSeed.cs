// <copyright file="AssociationsGovernanceSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The identifiers of a seeded meeting, its ballots and its records.</summary>
/// <param name="Base">The association seed.</param>
/// <param name="HeldMeetingId">A meeting in session.</param>
/// <param name="DraftMeetingId">A meeting still in preparation.</param>
/// <param name="ParticipantId">The adult member called to the held meeting.</param>
/// <param name="OpenBallotId">A draft ballot of the held meeting, open ballot.</param>
/// <param name="SecretBallotId">A secret ballot already open.</param>
/// <param name="EarlyBallotId">A ballot of the draft meeting.</param>
/// <param name="FreeItemId">A point of the draft meeting without application.</param>
/// <param name="ResourceId">A bookable room.</param>
/// <param name="ClosedResourceId">A room that cannot be booked.</param>
public sealed record AssociationsGovernanceSeed(
    AssociationsSeed Base,
    Guid HeldMeetingId,
    Guid DraftMeetingId,
    Guid ParticipantId,
    Guid OpenBallotId,
    Guid SecretBallotId,
    Guid EarlyBallotId,
    Guid FreeItemId,
    Guid ResourceId,
    Guid ClosedResourceId);
