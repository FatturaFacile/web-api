// <copyright file="LookupEbillParticipantQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissEbill.Gateways;
using MediatR;

namespace FatturaFacile.Application.SwissEbill.Participants;

/// <summary>
/// Asks the participant directory for one identifier, without touching a customer. The answer is cached, so this is
/// not a pure read.
/// </summary>
public sealed record LookupEbillParticipantQuery : IRequest<ParticipantRecord?>
{
    /// <summary>Gets the kind of identifier.</summary>
    public string? LookupType { get; init; }

    /// <summary>Gets the identifier.</summary>
    public string? LookupValue { get; init; }

    /// <summary>Gets a value indicating whether the cache is ignored.</summary>
    public bool ForceRefresh { get; init; }
}
