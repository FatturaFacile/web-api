// <copyright file="SetMemberSuspensionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Suspends a member of the current company, or gives the access back; role and module levels stay.
/// </summary>
/// <param name="UserId">The member.</param>
/// <param name="Suspended">Whether the access is closed.</param>
public sealed record SetMemberSuspensionCommand(Guid UserId, bool Suspended) : IRequest<Guid>;
