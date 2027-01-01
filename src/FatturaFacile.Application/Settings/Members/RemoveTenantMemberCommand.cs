// <copyright file="RemoveTenantMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Removes the access of a member to the current company; the account stays.
/// </summary>
/// <param name="UserId">The member.</param>
public sealed record RemoveTenantMemberCommand(Guid UserId) : IRequest<Guid>;
