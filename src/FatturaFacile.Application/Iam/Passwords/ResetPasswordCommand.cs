// <copyright file="ResetPasswordCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Sets a new password with the token of a reset link.
/// </summary>
/// <param name="Token">The opaque token of the link.</param>
/// <param name="Password">The new password.</param>
/// <param name="PasswordConfirmation">The repeated password.</param>
public sealed record ResetPasswordCommand(string? Token, string? Password, string? PasswordConfirmation) : ICommand<bool>, ITransactionalRequest;
