// <copyright file="KnownUserDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;

namespace FatturaFacile.UnitTests.Application;

/// <summary>A user directory that knows one user (named "Known") and counts the lookups.</summary>
internal sealed class KnownUserDirectory : IUserDirectory
{
    /// <summary>Gets or sets the user that exists.</summary>
    public Guid? Known { get; set; }

    /// <summary>Gets the number of lookups.</summary>
    public int Lookups { get; private set; }

    /// <inheritdoc/>
    public Task<UserInfo?> FindAsync(Guid userId, CancellationToken cancellationToken)
    {
        Lookups++;
        var info = userId == Known ? new UserInfo { Id = userId, Name = "Known", Email = "known@api.test", Locale = "en" } : null;
        return Task.FromResult<UserInfo?>(info);
    }

    /// <inheritdoc/>
    public Task SetPreferredTenantAsync(Guid userId, Guid? tenantId, CancellationToken cancellationToken) => Task.CompletedTask;
}
