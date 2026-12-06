// <copyright file="VerifyTwoFactorChallengeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Answers a second factor challenge. It is deliberately not transactional: a failed answer is audited and counted
/// even though the request ends with an error.
/// </summary>
/// <param name="ChallengeToken">The token returned by the sign-in.</param>
/// <param name="Code">The authenticator app code.</param>
/// <param name="RecoveryCode">The recovery code.</param>
/// <param name="EmailCode">The e-mailed code.</param>
/// <param name="SmsCode">The SMS code.</param>
/// <param name="PushRequestId">The approved push request.</param>
/// <param name="RememberDevice">Whether to issue a trusted device token.</param>
/// <param name="DeviceName">The label of the trusted device.</param>
public sealed record VerifyTwoFactorChallengeCommand(
    string? ChallengeToken,
    string? Code,
    string? RecoveryCode,
    string? EmailCode,
    string? SmsCode,
    string? PushRequestId,
    bool RememberDevice,
    string? DeviceName) : ICommand<ChallengeOutcome>;
