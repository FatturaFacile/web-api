// <copyright file="IAnonymousRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Primitives;

/// <summary>
/// Marks a row that must not tell when, by whom or in which order it was written, such as the voters and the votes of a
/// secret ballot (Laravel "BallotVote"/"BallotVoter": no timestamps, random UUIDv4 key). Such rows get no audit stamps
/// and a random identifier instead of a time-ordered UUIDv7, so that two tables written together cannot be matched.
/// </summary>
public interface IAnonymousRecord;
