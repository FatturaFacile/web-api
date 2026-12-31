// <copyright file="IActingUser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Abstractions;

/// <summary>Lets work done for somebody (a scheduled export) run with that user's permissions.</summary>
public interface IActingUser
{
    /// <summary>Makes <see cref="ICurrentUserService"/> report the given user until the result is disposed.</summary>
    /// <param name="userId">The user.</param>
    /// <returns>The scope that restores the caller.</returns>
    public IDisposable ActAs(Guid userId);
}
