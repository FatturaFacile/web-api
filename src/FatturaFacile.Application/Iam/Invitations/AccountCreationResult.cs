// <copyright file="AccountCreationResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Invitations;

/// <summary>
/// The outcome of creating an account for an invitee.
/// </summary>
/// <param name="UserId">The new account, or <see langword="null"/> when the creation failed.</param>
/// <param name="Errors">The reasons of a failure.</param>
public sealed record AccountCreationResult(Guid? UserId, IReadOnlyList<string> Errors)
{
    /// <summary>
    /// Gets a value indicating whether the account was created.
    /// </summary>
    public bool Succeeded => UserId is not null;
}
