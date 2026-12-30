// <copyright file="DistributeMinutesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Meetings;
using MediatR;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Sends approved minutes to the participants of the meeting.</summary>
/// <param name="Id">The minutes.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Mode">Everybody, those not reached yet or a selection.</param>
/// <param name="MemberIds">The selection.</param>
public sealed record DistributeMinutesCommand(Guid Id, string? Channel, string? Mode, IReadOnlyList<Guid>? MemberIds)
    : IRequest<IReadOnlyList<MeetingDeliveryDto>>;
