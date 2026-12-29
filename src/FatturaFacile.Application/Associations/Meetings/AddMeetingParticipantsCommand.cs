// <copyright file="AddMeetingParticipantsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Calls people from the registry to a meeting.</summary>
/// <param name="MeetingId">The meeting.</param>
/// <param name="Source">Members, board, a registry type or a selection.</param>
/// <param name="MemberIds">The selection.</param>
/// <param name="RegistryTypeId">The registry type.</param>
/// <param name="SocialRoleIds">Only these offices of the board.</param>
/// <param name="Eligible">Whether the adults added can vote.</param>
public sealed record AddMeetingParticipantsCommand(Guid MeetingId, string? Source, IReadOnlyList<Guid>? MemberIds, Guid? RegistryTypeId, IReadOnlyList<Guid>? SocialRoleIds, bool? Eligible) : IRequest<AddMeetingParticipantsResultDto>;
