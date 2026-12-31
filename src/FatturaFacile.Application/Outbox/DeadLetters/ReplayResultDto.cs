// <copyright file="ReplayResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox.DeadLetters;

/// <summary>The outcome of a replay.</summary>
/// <param name="Replayed">How many messages are due again.</param>
/// <param name="MessageIds">The replayed messages.</param>
/// <param name="Remaining">Whether selected messages are left, because one call replays a bounded number.</param>
public sealed record ReplayResultDto(int Replayed, IReadOnlyList<Guid> MessageIds, bool Remaining);
