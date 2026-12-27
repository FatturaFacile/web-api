// <copyright file="ISessionOriginStamper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Siem;

/// <summary>Completes a new session with its origin and refuses the sessions of blocked addresses.</summary>
public interface ISessionOriginStamper
{
    /// <summary>Stamps a session that is about to be stored.</summary>
    /// <param name="session">The new session.</param>
    public void Stamp(UserSession session);
}
