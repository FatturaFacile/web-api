// <copyright file="BeginTwoFactorSetupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Starts the enrolment of an authenticator app; the second factor stays off until it is confirmed.
/// </summary>
/// <param name="CurrentPassword">The current password of the user.</param>
public sealed record BeginTwoFactorSetupCommand(string? CurrentPassword) : ICommand<TwoFactorSetupDto>, ITransactionalRequest;
