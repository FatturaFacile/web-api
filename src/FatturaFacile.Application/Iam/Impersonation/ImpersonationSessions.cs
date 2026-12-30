// <copyright file="ImpersonationSessions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Impersonation;

/// <summary>How impersonation sessions are recognised among the sessions of an account.</summary>
public static class ImpersonationSessions
{
    /// <summary>The start of the authentication method of an impersonation session, followed by the actor.</summary>
    public const string MethodPrefix = "imp:";

    /// <summary>The longest an impersonation lasts, in minutes.</summary>
    public const int MaxMinutes = 30;

    /// <summary>Gets the authentication method of the sessions an actor opens.</summary>
    /// <param name="actorId">The actor.</param>
    /// <returns>The method.</returns>
    public static string MethodFor(Guid actorId) => MethodPrefix + actorId.ToString("N");
}
