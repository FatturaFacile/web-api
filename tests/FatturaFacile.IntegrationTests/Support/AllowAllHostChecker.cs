// <copyright file="AllowAllHostChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Treats every host as public except "localhost", so no name is resolved.</summary>
public sealed class AllowAllHostChecker : IPublicHostChecker
{
    /// <inheritdoc/>
    public Task<bool> IsAllowedAsync(string host, CancellationToken cancellationToken) =>
        Task.FromResult(!string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase));
}
