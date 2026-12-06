// <copyright file="ChallengeAnswer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// The answer a user gives to a second factor challenge: the first filled field selects the method.
/// </summary>
/// <param name="Code">The authenticator app code.</param>
/// <param name="RecoveryCode">The recovery code.</param>
/// <param name="EmailCode">The e-mailed code.</param>
/// <param name="SmsCode">The SMS code.</param>
/// <param name="PushRequestId">The push request identifier.</param>
public sealed record ChallengeAnswer(string? Code, string? RecoveryCode, string? EmailCode, string? SmsCode, string? PushRequestId)
{
    /// <summary>
    /// Gets the selected method, or <see langword="null"/> when no field is filled.
    /// </summary>
    public string? Method => Select().Method;

    /// <summary>
    /// Gets the secret of the selected method (empty when none).
    /// </summary>
    public string Secret => Select().Secret ?? string.Empty;

    private (string? Method, string? Secret) Select()
    {
        if (!string.IsNullOrWhiteSpace(Code))
        {
            return (FactorMethods.Totp, Code);
        }

        if (!string.IsNullOrWhiteSpace(RecoveryCode))
        {
            return (FactorMethods.Recovery, RecoveryCode);
        }

        if (!string.IsNullOrWhiteSpace(EmailCode))
        {
            return (FactorMethods.Email, EmailCode);
        }

        if (!string.IsNullOrWhiteSpace(SmsCode))
        {
            return (FactorMethods.Sms, SmsCode);
        }

        return !string.IsNullOrWhiteSpace(PushRequestId) ? (FactorMethods.Push, PushRequestId) : (null, null);
    }
}
