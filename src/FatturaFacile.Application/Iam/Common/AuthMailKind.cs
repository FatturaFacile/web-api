// <copyright file="AuthMailKind.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Common;

/// <summary>
/// The kinds of message sent by the authentication flows.
/// </summary>
public enum AuthMailKind
{
    /// <summary>
    /// A password reset link.
    /// </summary>
    PasswordReset = 0,

    /// <summary>
    /// An e-mail address verification link.
    /// </summary>
    EmailVerification = 1,

    /// <summary>
    /// A one-time second factor code (the token is the code itself).
    /// </summary>
    TwoFactorCode = 2,

    /// <summary>
    /// The access request of the user was approved; the token carries no value.
    /// </summary>
    AccessApproved = 3,

    /// <summary>
    /// The access request of the user was rejected; the token carries no value.
    /// </summary>
    AccessRejected = 4,

    /// <summary>
    /// The support account was created; the token is its initial password and must never be logged.
    /// </summary>
    SupportBootstrapped = 5,

    /// <summary>The link of an invitation to join a company.</summary>
    Invitation = 6,
}
