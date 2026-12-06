// <copyright file="SessionValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sessions;

/// <summary>
/// The verdict on a session presented by an authenticated request.
/// </summary>
public enum SessionValidation
{
    /// <summary>
    /// The session is valid.
    /// </summary>
    Valid = 0,

    /// <summary>
    /// The session was revoked or does not exist.
    /// </summary>
    Revoked = 1,

    /// <summary>
    /// The session exceeded the idle or absolute timeout of the security policy.
    /// </summary>
    Expired = 2,
}
