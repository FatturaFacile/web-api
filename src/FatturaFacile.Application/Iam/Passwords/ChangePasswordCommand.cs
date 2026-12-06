// <copyright file="ChangePasswordCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Changes the password of the signed-in user. A user with a second factor must also present a TOTP or recovery code.
/// </summary>
/// <param name="CurrentPassword">The current password.</param>
/// <param name="Password">The new password.</param>
/// <param name="PasswordConfirmation">The repeated new password.</param>
/// <param name="Code">The TOTP code.</param>
/// <param name="RecoveryCode">The recovery code.</param>
public sealed record ChangePasswordCommand(string? CurrentPassword, string? Password, string? PasswordConfirmation, string? Code, string? RecoveryCode)
    : ICommand<bool>, ITransactionalRequest;
