// <copyright file="MobileSyncQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// What the delta sync asks the reader for.
/// </summary>
/// <param name="Entity">The entity.</param>
/// <param name="UserId">The signed-in user, for the entities that only show their own records.</param>
/// <param name="Since">Only the records changed at or after this instant, when set.</param>
/// <param name="After">Only the records after this position, when set.</param>
/// <param name="Limit">The most records of a page.</param>
public sealed record MobileSyncQuery(string Entity, Guid UserId, DateTime? Since, MobileSyncCursor? After, int Limit);
