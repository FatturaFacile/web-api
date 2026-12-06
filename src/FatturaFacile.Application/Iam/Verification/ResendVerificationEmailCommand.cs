// <copyright file="ResendVerificationEmailCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Verification;

/// <summary>
/// Sends the verification link again. The answer never reveals whether the address belongs to an account.
/// </summary>
/// <param name="Email">The e-mail address of the account.</param>
public sealed record ResendVerificationEmailCommand(string? Email) : ICommand<bool>, ITransactionalRequest;
