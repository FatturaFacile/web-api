// <copyright file="ResetMemberTwoFactorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Resets the second factor of a member who lost the authenticator: the factor is removed, the trusted devices are
/// forgotten and every session of the member ends.
/// </summary>
/// <param name="UserId">The member.</param>
public sealed record ResetMemberTwoFactorCommand(Guid UserId) : ICommand<bool>, ITransactionalRequest;
