// <copyright file="ChallengeOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// The result of a correctly answered challenge: the account to sign in.
/// </summary>
/// <param name="UserId">The account that passed the second factor.</param>
/// <param name="UseCookies">Whether the challenge was opened for a cookie sign-in.</param>
/// <param name="TrustedDeviceToken">The plain trusted device token when the user asked to remember the device.</param>
public sealed record ChallengeOutcome(Guid UserId, bool UseCookies, string? TrustedDeviceToken);
