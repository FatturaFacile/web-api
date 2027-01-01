// <copyright file="UnlockMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Clears the failed sign-in attempts and the lock of a member of the current company.
/// </summary>
/// <param name="UserId">The member.</param>
public sealed record UnlockMemberCommand(Guid UserId) : IRequest<Guid>;
