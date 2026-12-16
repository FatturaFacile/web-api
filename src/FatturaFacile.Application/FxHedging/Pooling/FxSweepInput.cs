// <copyright file="FxSweepInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The account of a participant the sweep plan starts from.</summary>
/// <param name="ParticipantId">The participant.</param>
/// <param name="Balance">The balance of the account of the participant.</param>
/// <param name="Floor">The lower limit of the band the balance may stay in, or <see langword="null"/>.</param>
/// <param name="Ceiling">The upper limit of the band the balance may stay in, or <see langword="null"/>.</param>
public sealed record FxSweepInput(Guid ParticipantId, decimal Balance, decimal? Floor, decimal? Ceiling);
