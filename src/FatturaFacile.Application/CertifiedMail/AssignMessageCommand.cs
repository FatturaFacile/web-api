// <copyright file="AssignMessageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Assigns a message to a member of the company and/or a role.</summary>
/// <param name="Id">The message.</param>
/// <param name="UserId">The member.</param>
/// <param name="Role">The role.</param>
public sealed record AssignMessageCommand(Guid Id, Guid? UserId, string? Role) : ICommand<MessageDetailDto>;
