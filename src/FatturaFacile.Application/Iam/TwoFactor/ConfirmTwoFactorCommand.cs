// <copyright file="ConfirmTwoFactorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Confirms the pending authenticator with a code, which enables the second factor.
/// </summary>
/// <param name="Code">The code shown by the authenticator app.</param>
public sealed record ConfirmTwoFactorCommand(string? Code) : ICommand<RecoveryCodesDto>, ITransactionalRequest;
