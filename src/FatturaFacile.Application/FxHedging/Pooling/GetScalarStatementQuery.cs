// <copyright file="GetScalarStatementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Reads the Hamburg scalar statements of the intercompany current accounts of a pool for a period.</summary>
public sealed record GetScalarStatementQuery : IQuery<IReadOnlyList<ScalarStatementDto>>
{
    /// <summary>Gets the pool.</summary>
    public Guid PoolId { get; init; }

    /// <summary>Gets the first day of the period, as sent.</summary>
    public string? From { get; init; }

    /// <summary>Gets the last day of the period, as sent.</summary>
    public string? To { get; init; }

    /// <summary>Gets the participant, as sent; every participant when it is left out.</summary>
    public string? ParticipantId { get; init; }
}
