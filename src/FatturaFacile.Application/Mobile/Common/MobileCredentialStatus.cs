// <copyright file="MobileCredentialStatus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The outcome of the check of the credentials of a mobile sign-in.
/// </summary>
public enum MobileCredentialStatus
{
    /// <summary>The credentials are right and the account may sign in.</summary>
    Verified = 0,

    /// <summary>The account does not exist or the password is wrong.</summary>
    Invalid = 1,

    /// <summary>The account is locked after too many failed attempts.</summary>
    LockedOut = 2,

    /// <summary>The account is deactivated or its e-mail address is not verified.</summary>
    NotAllowed = 3,
}
