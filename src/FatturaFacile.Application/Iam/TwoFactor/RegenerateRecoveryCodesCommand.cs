// <copyright file="RegenerateRecoveryCodesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Replaces the recovery codes of the signed-in user; the previous codes stop working.
/// </summary>
/// <param name="CurrentPassword">The current password of the user.</param>
public sealed record RegenerateRecoveryCodesCommand(string? CurrentPassword) : ICommand<RecoveryCodesDto>, ITransactionalRequest;
