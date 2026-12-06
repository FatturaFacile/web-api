// <copyright file="BeginLoginChallengeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Checks the password of a sign-in and opens a second factor challenge when the account needs one. The answer is
/// <see langword="null"/> when the regular sign-in must continue (unknown account, wrong password, inactive or locked
/// account, no second factor, or a valid trusted device).
/// </summary>
/// <param name="Email">The e-mail address.</param>
/// <param name="Password">The password.</param>
/// <param name="UseCookies">Whether the sign-in uses the session cookie.</param>
/// <param name="TrustedDeviceToken">The trusted device token the client holds, when any.</param>
public sealed record BeginLoginChallengeCommand(string Email, string Password, bool UseCookies, string? TrustedDeviceToken)
    : ICommand<LoginChallengeResult?>, ITransactionalRequest;
