// <copyright file="FactorMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// The second factor methods a user can enrol and answer a challenge with.
/// </summary>
public static class FactorMethods
{
    /// <summary>The authenticator app (time-based one-time password).</summary>
    public const string Totp = "totp";

    /// <summary>A one-time code sent by e-mail.</summary>
    public const string Email = "email";

    /// <summary>A one-time code sent by SMS.</summary>
    public const string Sms = "sms";

    /// <summary>A push approval on a trusted mobile device.</summary>
    public const string Push = "push";

    /// <summary>A single-use recovery code (always accepted, never enrolled).</summary>
    public const string Recovery = "recovery_code";

    /// <summary>
    /// Determines whether a method is one of the channels that deliver a code to the user (e-mail and SMS).
    /// </summary>
    /// <param name="method">The method.</param>
    /// <returns><see langword="true"/> for "email" and "sms".</returns>
    public static bool IsCodeChannel(string? method) =>
        string.Equals(method, Email, StringComparison.Ordinal) || string.Equals(method, Sms, StringComparison.Ordinal);
}
