// <copyright file="AcceptInvitationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// Accepts a tenant invitation. An invitee without an account must send the name and the password of the new account;
/// an invitee who already has an account must be signed in with it.
/// </summary>
/// <param name="Token">The opaque token of the invitation link.</param>
/// <param name="Name">The display name of a new account.</param>
/// <param name="Password">The password of a new account.</param>
/// <param name="PasswordConfirmation">The confirmation of the password.</param>
public sealed record AcceptInvitationCommand(string? Token, string? Name, string? Password, string? PasswordConfirmation)
    : ICommand<InvitationAcceptedDto>, ITransactionalRequest;
